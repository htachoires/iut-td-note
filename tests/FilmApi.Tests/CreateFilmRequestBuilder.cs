using FilmApi.Models;

namespace FilmApi.Tests;

public class CreateFilmRequestBuilder
{
    private string _title = "Dune";
    private string _summary = "Un jeune duc...";
    private int _year = 2021;
    private int _durationMinutes = 155;
    private DateTime _releaseDate = new DateTime(2021, 9, 15);
    private Director _director = new DirectorBuilder().Build();
    private List<Genre> _genres = new GenreListBuilder().Build();
    private List<Actor> _actors = new ActorListBuilder().Build();
    private Country _productionCountry = new CountryBuilder().Build();

    public CreateFilmRequest Build()
    {
        return new CreateFilmRequest(
            Title: _title,
            Summary: _summary,
            Year: _year,
            DurationMinutes: _durationMinutes,
            ReleaseDate: _releaseDate,
            Director: _director,
            Genres: _genres,
            Actors: _actors,
            ProductionCountry: _productionCountry
        );
    }

    public CreateFilmRequestBuilder WithReleaseDate(DateTime releaseDate)
    {
        _releaseDate = releaseDate;
        return this;
    }
}