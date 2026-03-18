using FilmApi.Models;
using FilmApi.Services;
using FilmApi.Repositories;
using FilmApi.Tests.Builders;
using NSubstitute;
using VerifyXunit;

namespace FilmApi.Tests;

/// <summary>
/// Snapshot test : vérifie un DTO complexe (Film avec Réalisateur, Acteurs, Genres)
/// via un snapshot Verify au lieu d'une série d'Assert.Equal.
/// </summary>
public class FilmDetailSnapshotTests : VerifyBase
{
    public FilmDetailSnapshotTests() : base() { }

    [Fact]
    public async Task GetById_Returns_Complex_Film_Structure()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        var film = new FilmBuilder()
            .WithId("film-abc-123")
            .WithTitle("Dune")
            .WithSummary("Sur la planète Arrakis...")
            .WithYear(2021)
            .WithDurationMinutes(155)
            .WithReleaseDate(new DateTime(2021, 9, 15))
            .WithDirector(new DirectorBuilder()
                .WithId("dir-1")
                .Build())
            .WithActors(new List<Actor>
            {
                new ActorBuilder().WithId("a1").Build(),
                new ActorBuilder()
                    .WithId("a2")
                    .WithLastName("Zendaya")
                    .WithFirstName("")
                    .WithRole("Chani")
                    .Build()
            })
            .WithGenres(new List<Genre>
            {
                new GenreBuilder().Build(),
                new GenreBuilder().WithId("g2").WithName("Aventure").Build()
            })
            .Build();
        substituteRepo.GetByIdAsync("film-abc-123").Returns(film);
        var service = new FilmService(substituteRepo);

        // Act
        var result = await service.GetByIdAsync("film-abc-123");

        // Assert
        await Verify(result)
            .ScrubMember<Film>(f => f.Id)
            .ScrubMember<Director>(d => d.Id)
            .ScrubMember<Actor>(a => a.Id)
            .ScrubMember<Genre>(g => g.Id)
            .ScrubMember<Film>(f => f.ReleaseDate)
            .ScrubMember<Director>(d => d.BirthDate);
    }
}
