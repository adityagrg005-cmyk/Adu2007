using System.Text.Json.Serialization;

namespace GameLeaderboard.Models;

/// <summary>One player's statistics for one game.</summary>
public class GameRecord
{
    public const int MaxTitleLength = 40;
    public const double MaxHours = 100_000;

    [JsonInclude]
    public string Title { get; private set; } = "";

    [JsonInclude]
    public double HoursPlayed { get; private set; }

    [JsonInclude]
    public int HighScore { get; private set; }

    // Used by the JSON reader.
    [JsonConstructor]
    private GameRecord() { }

    public GameRecord(string title, double hours, int score)
    {
        title = title?.Trim() ?? "";
        if (title.Length == 0 || title.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Game title must be 1 to {MaxTitleLength} characters.");
        }

        Title = title;
        SetStats(hours, score);
    }

    
    public void AddSession(double hours, int score)
    {
        SetStats(HoursPlayed + hours, Math.Max(HighScore, score));
    }

    /// <summary>Replaces the stats, used to correct a mistake.</summary>
    public void SetStats(double hours, int score)
    {
        if (!AreValidStats(hours, score))
        {
            throw new ArgumentException($"Hours must be 0 to {MaxHours} and score cannot be negative.");
        }

        HoursPlayed = hours;
        HighScore = score;
    }

    public static bool AreValidStats(double hours, int score) =>
        double.IsFinite(hours) && hours >= 0 && hours <= MaxHours && score >= 0;
}