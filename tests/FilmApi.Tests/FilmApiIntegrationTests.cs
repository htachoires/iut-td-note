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
}
