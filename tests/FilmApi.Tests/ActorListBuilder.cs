using FilmApi.Models;

namespace FilmApi.Tests;

public class ActorListBuilder
{
    private Actor _actor1 = new ActorBuilder().Build();
    private Actor _actor2 = new ActorBuilder().Build();

    public List<Actor> Build()
    {
        List<Actor> actors = new List<Actor>();
        actors.Add(_actor1);
        actors.Add(_actor2);
        return actors;
    }
}