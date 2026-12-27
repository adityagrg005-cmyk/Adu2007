namespace GameLeaderboard.Services;

/// <summary>One line of the game library.</summary>
public record GameSummary(string Title, int Players, double TotalHours, int TopScore);