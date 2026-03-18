using FilmApi.Models;

namespace FilmApi.Tests;

public class FilmBuilder
{
    private string _id = string.Empty;
    private string _title = string.Empty;
    private string _summary = "summary";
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
}