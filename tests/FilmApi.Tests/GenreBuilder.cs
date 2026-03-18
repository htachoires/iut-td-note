using FilmApi.Models;

namespace FilmApi.Tests;

public class GenreBuilder
{
    private string _id = "1";
    private string _name = "action";

    public Genre Build()
    {
        return new Genre
        {
            Id = _id,
            Name = _name
        };
    }
}