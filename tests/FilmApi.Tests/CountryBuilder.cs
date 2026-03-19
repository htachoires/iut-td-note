using FilmApi.Models;

namespace FilmApi.Tests;

public class CountryBuilder
{
    private string _code = "1";
    private string _name = "France";

    public Country Build()
    {
        return new Country
        {
            Code = _code,
            Name = _name
        };
    }
}