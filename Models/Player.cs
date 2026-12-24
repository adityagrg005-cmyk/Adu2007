using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace GameLeaderboard.Models;

public class Player : Entity
{
    private List<GameRecord> _games = new();

    [JsonInclude]
    public string Username { get; private set; } = "";

    [JsonInclude]
    public IReadOnlyList<GameRecord> Games
    {
        get => _games;
        private set => _games = value?.ToList() ?? new List<GameRecord>();
    }

    [JsonIgnore]
    public double TotalHours => _games.Sum(g => g.HoursPlayed);

    [JsonIgnore]
    public int BestScore => _games.Count == 0 ? 0 : _games.Max(g => g.HighScore);

    // Used by the JSON reader.
    [JsonConstructor]
    private Player() { }

    public Player(int id, string username)
    {
        if (!IsValidUsername(username))
        {
            throw new ArgumentException("Username must be 3 to 20 letters, numbers or underscores.");
        }

        Id = id;
        Username = username;
    }

    public static bool IsValidUsername(string? username) =>
        username is not null && Regex.IsMatch(username, @"^[A-Za-z0-9_]{3,20}\z");

    public GameRecord? FindGame(string title) =>
        _games.Find(g => g.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase));

    public void RecordSession(string title, double hours, int score)
    {
        // Check the new values on their own first, so a negative number is never added.
        var session = new GameRecord(title, hours, score);
        GameRecord? existing = FindGame(session.Title);

        if (existing is null)
        {
            _games.Add(session);
        }
        else
        {
            existing.AddSession(hours, score);
        }
    }

    public override string Describe() =>
        $"#{Id,-4} {Username,-20} Hours: {TotalHours,8:0.0}   Best score: {BestScore,8}";
}