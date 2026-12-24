namespace GameLeaderboard.Models;


public abstract class Entity
{
    public int Id { get; init; }

    
    public abstract string Describe();
}