using FilmApi.Models;

namespace FilmApi.Tests;

public class CreateFilmRequestBuilder
{
    public string _id = "film1";
    public string _title = "Dune";
    public string _summary = "Un jeune duc...";
    public int _year = 2021;
    public int _durationMinutes = 155;
    public DateTime _releaseDate = new DateTime(2021, 9, 15);
    public Director _director = new DirectorBuilder().Build();
    public List<GenreBuilder> _genres = [new(), new GenreBuilder()];
    public List<ActorBuilder> _actors = [new(), new ActorBuilder()];
    public Country? _productionCountry = new CountryBuilder().Build();

    public CreateFilmRequest Build(){

        return new CreateFilmRequest(
            Title: _title,
            Summary: _summary,
            Year: _year,
            DurationMinutes: _durationMinutes,
            ReleaseDate: _releaseDate,
            Director: _director,
            Genres: _genres.Select(g => g.Build()).ToList(),
            Actors: _actors.Select(x => x.Build()).ToList(),
            ProductionCountry: _productionCountry
        );
    }
    
    public CreateFilmRequestBuilder WithTitle(string title){
        _title = title;
        return this;
    }

    public CreateFilmRequestBuilder WithYear(int year)
    {
        _year = year;
        return this;
    }

    public CreateFilmRequestBuilder WithDirector(DirectorBuilder director){
        _director = director.Build();
        return this;
    }
}