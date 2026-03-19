using FilmApi.Models;

namespace FilmApi.Tests;

public class ActorBuilder
{
    private string _id = Guid.NewGuid().ToString();
    private string _lastName = "Doe";
    private string _firstName = "John";
    private string _role = "user";

    public Actor Build()
    {
        return new Actor
        {
            Id = _id,
            LastName = _lastName,
            FirstName = _firstName,
            Role = _role
        };
    }
}