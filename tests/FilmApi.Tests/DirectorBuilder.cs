using FilmApi.Models;

namespace FilmApi.Tests;

public class DirectorBuilder
{
    private string _id = Guid.NewGuid().ToString();
    private string _lastName = "Doe";
    private string _firstName = "John";
    private string _nationality = "French";
    private DateTime? _birthDate = DateTime.UtcNow;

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

    public DirectorBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }
}