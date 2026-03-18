using FilmApi.Models;

namespace FilmApi.Tests;

public class FilmBuilder
{
    private string _id = "film1";
    private string _title = "Dune";
    private string _summary = "Un jeune duc...";
    private int _year = DateTime.UtcNow.Year;
    private int _durationMinutes = 1;
    private DateTime? _releaseDate = DateTime.UtcNow;
    private Director _director = new DirectorBuilder().Build();
    private List<Genre> _genres = new GenreListBuilder().Build();
    private List<Actor> _actors = new ActorListBuilder().Build();
    private Country? _productionCountry = new CountryBuilder().Build();

    public Film Build()
    {
        return new Film
        {
            Id = _id,
            Title = _title,
            Summary = _summary,
            Year = _year,
            DurationMinutes = _durationMinutes,
            ReleaseDate = _releaseDate,
            Director = _director,
            Genres = _genres,
            Actors = _actors,
            ProductionCountry = _productionCountry
        };
    }

    public FilmBuilder WithId(string id)
    {
        _id = id;
        return this;
    }

    public FilmBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public FilmBuilder WithYear(int year)
    {
        _year = year;
        return this;
    }

    public FilmBuilder WithDirector(Director director)
    {
        _director = director;
        return this;
    }
}