using FilmApi.Models;

namespace FilmApi.Tests;

public class GenreListBuilder
{
    private Genre _genre1 = new GenreBuilder().Build();
    private Genre _genre2 = new GenreBuilder().Build();

    public List<Genre> Build()
    {
        List<Genre> genres = new List<Genre>();
        genres.Add(_genre1);
        genres.Add(_genre2);
        return genres;
    }
}