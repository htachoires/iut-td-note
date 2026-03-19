using FilmApi.Models;

namespace FilmApi.Tests;
public class DirectorBuilder
{
    private string _id = "d1";
    private string _lastName = "Villeneuve";
    private string _firstName = "Denis";
    private string _nationality = "CA";
    private DateTime _birthDate = new DateTime(1967, 10, 3);

    public Director Build()
    {
        return new Director
        {
            Id = _id,
            LastName = _lastName,
            FirstName = _firstName,
            Nationality = _nationality,
            BirthDate = _birthDate,
        };
    }
    
    public DirectorBuilder WithLastName(String lastName)
    {
        _lastName = lastName;
        return this;
    }
    
    public DirectorBuilder WithId(string id)
    {
        _id = id;
        return this;
    }
}