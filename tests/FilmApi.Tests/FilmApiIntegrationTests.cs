using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FilmApi.Models;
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
        var request = new CreateFilmRequestBuilder()
            .WithYear(2024)
            .WithTitle("Mon Film")
            .Build();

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
        var director = new DirectorBuilder()
            .WithLastName("Martin");
        var request = new CreateFilmRequestBuilder()
            .WithTitle("Film pour GET")
            .WithDirector(director)
            .Build();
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
    public async Task GET_film_Year_When_Year_Returns_200_After_Post()
    {
        //On s'est basé sur Year alors que c'était ReleaseDate
        
        // Arrange
        var request1 = new CreateFilmRequestBuilder()
            .WithYear(2024)
            .Build();
        var request2 = new CreateFilmRequestBuilder()
            .WithYear(2023)
            .Build();
        var request3 = new CreateFilmRequestBuilder()
            .WithYear(2024)
            .Build();

        var postResponse1 = await _client.PostAsJsonAsync("/films", request1, JsonOptions);
        postResponse1.EnsureSuccessStatusCode();
        var created1 = await postResponse1.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created1);
        var postResponse2 = await _client.PostAsJsonAsync("/films", request2, JsonOptions);
        postResponse2.EnsureSuccessStatusCode();
        var created2 = await postResponse2.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created2);
        var postResponse3 = await _client.PostAsJsonAsync("/films", request3, JsonOptions);
        postResponse3.EnsureSuccessStatusCode();
        var created3 = await postResponse3.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created3);

        var yearToGet = 2024;

        // Act
        var response = await _client.GetAsync($"/films?releaseYear={yearToGet}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var films = await response.Content.ReadFromJsonAsync<PagedResult<Film>>(JsonOptions);
        Assert.NotNull(films);
        Assert.NotNull(films.Items);
        Assert.Contains(films.Items, x => x.Year == 2024);
    }
    
    [Fact]
    public async Task DELETE_films_id_Returns_200_After_Get()
    {
        // Arrange
        var request = new CreateFilmRequestBuilder()
            .WithYear(2024)
            .WithTitle("Mon Film")
            .Build();

        var postResponse = await _client.PostAsJsonAsync("/films", request, JsonOptions);
        postResponse.EnsureSuccessStatusCode();
        var created = await postResponse.Content.ReadFromJsonAsync<Film>(JsonOptions);
        Assert.NotNull(created);

        var deleteResponse = await _client.DeleteAsync($"/films/{created.Id}");
        deleteResponse.EnsureSuccessStatusCode();
        
        // Act
        var getResponse = await _client.GetAsync($"/films/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
