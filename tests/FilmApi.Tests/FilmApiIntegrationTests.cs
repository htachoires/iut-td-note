using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FilmApi.Models;
using FilmApi.Tests.Builders;
using Xunit;

namespace FilmApi.Tests;

/// <summary>
/// Tests d'intégration : HTTP → API → Service → Repository → MongoDB.
/// </summary>
public sealed class FilmApiIntegrationTests : IClassFixture<MongoFixture>, IAsyncLifetime, IDisposable
{
    private readonly MongoFixture _mongo;
    private readonly FilmApiAppFactory _factory;
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public FilmApiIntegrationTests(MongoFixture mongo)
    {
        _mongo = mongo;
        _factory = new FilmApiAppFactory(mongo);
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _mongo.InitializeAsync();
        await _mongo.ClearFilmsAsync();
    }

    public void Dispose() => _factory.Dispose();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task POST_films_Returns_201_And_Film()
    {
        // Arrange
        var request = new FilmBuilder()
            .WithTitle("Mon Film")
            .WithSummary("Résumé.")
            .WithYear(2024)
            .WithDurationMinutes(90)
            .WithReleaseDate(null)
            .WithDirector(new DirectorBuilder()
                .WithLastName("Dupont")
                .WithFirstName("Jean")
                .WithNationality("FR")
                .Build())
            .WithGenres(new List<Genre> { new GenreBuilder().WithName("Drame").Build() })
            .WithProductionCountry(new CountryBuilder().WithCode("FR").WithName("France").Build())
            .BuildRequest();

        // Act
        var response = await _client.PostAsJsonAsync("/films", request, JsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(film);
        Assert.False(string.IsNullOrEmpty(film.Id));
        Assert.Equal("Mon Film", film.Title);
        Assert.Equal(2024, film.Year);
    }

    [Fact]
    public async Task GET_films_id_Returns_200_After_Post()
    {
        // Arrange
        var request = new FilmBuilder()
            .WithTitle("Film pour GET")
            .WithSummary("Résumé GET")
            .WithYear(2023)
            .WithDurationMinutes(100)
            .WithReleaseDate(null)
            .WithDirector(new DirectorBuilder()
                .WithId("d2")
                .WithLastName("Martin")
                .WithFirstName("Marie")
                .WithNationality("FR")
                .WithBirthDate(null)
                .Build())
            .WithGenres(new List<Genre> { new GenreBuilder().WithId("g2").WithName("Comédie").Build() })
            .WithProductionCountry(null)
            .BuildRequest();
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var response = await _client.GetAsync($"/films/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var film = await response.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(film);
        Assert.Equal(created.Id, film.Id);
        Assert.Equal("Film pour GET", film.Title);
        Assert.Equal("Martin", film.Director.LastName);
    }

    [Fact]
    public async Task GET_films_With_ReleaseYear_Returns_Only_Films_From_That_Year()
    {
        // Arrange
        var request2021 = new FilmBuilder()
            .WithTitle("Film 2021")
            .WithYear(2021)
            .WithReleaseDate(new DateTime(2021, 6, 1))
            .WithDirector(new DirectorBuilder().Build())
            .BuildRequest();
        var request2022 = new FilmBuilder()
            .WithTitle("Film 2022")
            .WithYear(2022)
            .WithReleaseDate(new DateTime(2022, 3, 15))
            .WithDirector(new DirectorBuilder().Build())
            .BuildRequest();
        var request2021b = new FilmBuilder()
            .WithTitle("Film 2021 bis")
            .WithYear(2021)
            .WithReleaseDate(new DateTime(2021, 11, 20))
            .WithDirector(new DirectorBuilder().Build())
            .BuildRequest();

        await _client.PostAsJsonAsync("/films", request2021, JsonOptions);
        await _client.PostAsJsonAsync("/films", request2022, JsonOptions);
        await _client.PostAsJsonAsync("/films", request2021b, JsonOptions);

        // Act
        var response = await _client.GetAsync("/films?releaseYear=2021");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<Film>>(JsonOptions);
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, f => Assert.Equal(2021, f.ReleaseDate!.Value.Year));
    }

    [Fact]
    public async Task DELETE_films_id_Removes_Film()
    {
        // Arrange
        var request = new FilmBuilder()
            .WithTitle("Film à supprimer")
            .WithDirector(new DirectorBuilder().Build())
            .BuildRequest();
        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        // Act
        var deleteResponse = await _client.DeleteAsync($"/films/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await _client.GetAsync($"/films/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
