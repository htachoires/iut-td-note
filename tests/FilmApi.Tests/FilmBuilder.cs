using FilmApi.Models;

namespace FilmApi.Tests;

public class FilmBuilder
{
    public String _id = "film1";
    public String _title = "Dune";
    public String _summary = "Un jeune duc...";
    public int _year = 2021;
    public int _durationMinutes = 155;
    public DateTime _releaseDate = new DateTime(2021, 9, 15);
    public Director _director = new DirectorBuilder().Build();
    public List<GenreBuilder> _genres = [new(), new GenreBuilder()];
    public List<ActorBuilder> _actors = [new(), new ActorBuilder()];
    public Country? _productionCountry = new CountryBuilder().Build();

    public Film Build()
    {
        return new Film()
        {
            Id = _id,
            Title = _title,
            Summary = _summary,
            Year = _year,
            DurationMinutes = _durationMinutes,
            ReleaseDate = _releaseDate,
            Director = _director,
            Genres = _genres.Select(x => x.Build()).ToList(),
            Actors = _actors.Select(x => x.Build()).ToList(),
            ProductionCountry = _productionCountry
        };
    }

    public FilmBuilder WithId(String id)
    {
        _id = id;
        return this;
    }
    public FilmBuilder WithTitle(String title)
    {
        _title = title;
        return this;
    }
    public FilmBuilder WithYear(int year)
    {
        _year = year;
        return this;
    }
    
    public FilmBuilder withDirector(DirectorBuilder director){
        _director = director.Build();
        return this;
    }

    public FilmBuilder WithGenres(params GenreBuilder[] genres){
        _genres = genres.ToList();
        return this;
    }

    public FilmBuilder WithActor(params ActorBuilder[] actors){
        _actors = actors.ToList();
        return this;
    }

    public FilmBuilder WithSummary(string summary)
    {
        _summary = summary;
        return this;
    }
}