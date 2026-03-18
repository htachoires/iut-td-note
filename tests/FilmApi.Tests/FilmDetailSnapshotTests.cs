using FilmApi.Models;
using FilmApi.Services;
using FilmApi.Repositories;
using NSubstitute;
using Xunit;

namespace FilmApi.Tests;

/// <summary>
/// État initial du squelette : ce test vérifie un DTO complexe (Film avec Réalisateur, Acteurs, Genres)
/// via une longue série d'Assert.Equal.
/// </summary>
public class FilmDetailSnapshotTests
{
    private static Director CreateSampleDirector()
    {
        return new Director
        {
            Id = "dir-1",
            LastName = "Villeneuve",
            FirstName = "Denis",
            Nationality = "CA",
            BirthDate = new DateTime(1967, 10, 3)
        };
    }

    private static List<Actor> CreateSampleActorList()
    {
        return new List<Actor>
        {
            new() { Id = "a1", LastName = "Chalamet", FirstName = "Timothée", Role = "Paul Atréides" },
            new() { Id = "a2", LastName = "Zendaya", FirstName = "", Role = "Chani" }
        };
    }

    private static List<Genre> CreateSampleGenreList()
    {
        return new List<Genre>
        {
            new() { Id = "g1", Name = "Science-Fiction" },
            new() { Id = "g2", Name = "Aventure" }
        };
    }

    private static Film CreateSampleFilm(Director director, List<Actor> actors, List<Genre> genres)
    {
        return new Film
        {
            Id = "film-abc-123",
            Title = "Dune",
            Summary = "Sur la planète Arrakis...",
            Year = 2021,
            DurationMinutes = 155,
            ReleaseDate = new DateTime(2021, 9, 15),
            Director = director,
            Actors = actors,
            Genres = genres,
            ProductionCountry = new Country { Code = "US", Name = "États-Unis" }
        };
    }
    
    [Fact]
    public async Task GetById_Returns_Complex_Film_Structure()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        var director = CreateSampleDirector();
        var actors = CreateSampleActorList();
        var genres = CreateSampleGenreList();
        var film = CreateSampleFilm(director, actors, genres);
        
        substituteRepo.GetByIdAsync("film-abc-123").Returns(film);
        
        var service = new FilmService(substituteRepo);
        var settings = new VerifySettings();
        settings.ScrubInlineGuids();
        settings.ScrubInlineDateTimes("yyyy/MM/dd HH:mm:ss");
        
        // Act
        var result = await service.GetByIdAsync("film-abc-123");

        // Assert
        await Verify(result, settings);
    }
}
