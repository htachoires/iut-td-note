using System.Net;
using System.Net.Http.Json;
using FilmApi.Models;

namespace FilmApi.Tests;

public class FilmsApiIntegrationTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _mongo;
    private readonly FilmApiAppFactory _factory;
    private readonly HttpClient _client;
    
    public FilmsApiIntegrationTests(MongoFixture mongo)
    {
        _mongo = mongo;
        _factory = new FilmApiAppFactory(mongo);
        _client = _factory.CreateClient();
    }

    private async Task<List<string>> InitSampleData()
    {
        var ids = new List<string>();

        var films = new[]
        {
            new CreateFilmRequestBuilder().WithReleaseDate(new DateTime(1990, 1, 2)).Build(),
            new CreateFilmRequestBuilder().WithReleaseDate(new DateTime(2000, 1, 2)).Build(),
            new CreateFilmRequestBuilder().WithReleaseDate(new DateTime(1990, 1, 2)).Build(),
        };

        foreach (var film in films)
        {
            var response = await _client.PostAsJsonAsync("/films", film);
            response.EnsureSuccessStatusCode();
            var created = await response.Content.ReadFromJsonAsync<Film>();
            ids.Add(created!.Id);
        }

        return ids;
    }

    [Fact]
    public async Task GET_Films_Filtered_By_Released_Year_After_Post()
    {
        // Arrange
        InitSampleData();

        // Act
        var response = await _client.GetAsync("/films?releaseYear=1990");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedResult<Film>>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1990, result.Items[0].ReleaseDate?.Year);
        Assert.Equal(1990, result.Items[1].ReleaseDate?.Year);
    }
    
    [Fact]
    public async Task DELETE_Film_By_Id_Then_Check_It_Doesnt_Exist_Anymore()
    {
        // Arrange
        var filmIds = await InitSampleData();

        // Act
        var deleteResponse = await _client.DeleteAsync($"/films/{filmIds[0]}");

        // Assert — vérifier la suppression
        deleteResponse.EnsureSuccessStatusCode();

        // Vérifier que le film supprimé n'existe plus
        var getResponse = await _client.GetAsync($"/films/{filmIds[0]}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        var listResponse = await _client.GetAsync("/films");
        var result = await listResponse.Content.ReadFromJsonAsync<PagedResult<Film>>();
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
    }
}