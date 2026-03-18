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
    [Fact]
    public async Task GetById_Returns_Complex_Film_Structure()
    {
        //Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        
        var director = new DirectorBuilder()
            .WithId("dir-1");
        
        var actor1 = new ActorBuilder()
            .WithId("a1")
            .WithLastName("Chalamet")
            .WithFirstName("Timothée")
            .WithRole("Paul Atréides");
        var actor2 = new ActorBuilder()
            .WithId("a1")
            .WithLastName("Zendaya")
            .WithFirstName("")
            .WithRole("Chani");

        var genre1 = new GenreBuilder()
            .WithId("g1")
            .WithName("Science-Fiction");
        var genre2 = new GenreBuilder()
            .WithId("g2")
            .WithName("Aventure");

        var film = new FilmBuilder()
            .WithId("film-abc-123")
            .withDirector(director)
            .WithSummary("Sur la planète Arrakis...")
            .WithActor(actor1,actor2)
            .WithGenres(genre1, genre2)
            .Build();
        substituteRepo.GetByIdAsync("film-abc-123").Returns(film);
        

        //Act
        var service = new FilmService(substituteRepo);
        var result = await service.GetByIdAsync("film-abc-123");
        
        await Verify(result)
            .ScrubInlineDateTimes("yyyy-MM-dd");

    }
}
