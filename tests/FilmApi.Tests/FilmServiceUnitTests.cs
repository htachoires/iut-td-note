using FilmApi.Models;
using FilmApi.Repositories;
using FilmApi.Services;
using NSubstitute;
using Xunit;

namespace FilmApi.Tests;

/// <summary>
/// Tests unitaires du FilmService avec un mock du repository.
/// </summary>
public class FilmServiceUnitTests
{
    [Fact]
    public async Task CreateAsync_Calls_Repository_AddAsync_And_Returns_Film_With_Correct_Id_Title_Year()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        var expectedFilm = new FilmBuilder()
            .WithId("film1")
            .WithTitle("Dune")
            .WithYear(2021)
            .Build();
        
        substituteRepo
            .AddAsync(Arg.Any<Film>())
            .Returns(expectedFilm);

        var service = new FilmService(substituteRepo);
        var request = new CreateFilmRequestBuilder().Build();
        
        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Equal("film1", result.Id);
        Assert.Equal("Dune", result.Title);
        Assert.Equal(2021, result.Year);
    }
    
    [Fact]
    public async Task CreateAsync_Calls_Repository_AddAsync_And_Function_Called_Exactly_Once()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        var expectedFilm = new FilmBuilder()
            .WithTitle("Dune")
            .Build();
        
        substituteRepo
            .AddAsync(Arg.Any<Film>())
            .Returns(expectedFilm);
        
        var service = new FilmService(substituteRepo);
        var request = new CreateFilmRequestBuilder().Build();
        
        // Act
        await service.CreateAsync(request);

        // Assert
        await substituteRepo
            .Received(1)
            .AddAsync(Arg.Is<Film>(f => f.Title == "Dune"));
    }
    
    [Fact]
    public async Task GetByIdAsync_Returns_Film_When_Exists_And_Film_Has_Correct_Title_And_Correct_Director_LastName()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        var film = new FilmBuilder()
            .WithTitle("Inception")
            .WithDirector(new DirectorBuilder().WithLastName("Nolan").Build())
            .Build();
        
        substituteRepo.GetByIdAsync("f2").Returns(film);
        
        var service = new FilmService(substituteRepo);
        
        // Act
        var result = await service.GetByIdAsync("f2");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Inception", result.Title);
        Assert.Equal("Nolan", result.Director.LastName);
    }

    [Fact]
    public async Task DeleteAsync_Returns_True_When_Repository_Deletes()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        
        substituteRepo.DeleteByIdAsync("f1").Returns(true);
        
        var service = new FilmService(substituteRepo);

        // Act
        var result = await service.DeleteAsync("f1");

        // Assert
        Assert.True(result);
        await substituteRepo.Received(1).DeleteByIdAsync("f1");
    }

    [Fact]
    public async Task DeleteAsync_Returns_False_When_Not_Found()
    {
        // Arrange
        var substituteRepo = Substitute.For<IFilmRepository>();
        
        substituteRepo.DeleteByIdAsync("missing").Returns(false);
        
        var service = new FilmService(substituteRepo);

        // Act
        var result = await service.DeleteAsync("missing");

        // Assert
        Assert.False(result);
    }
}
