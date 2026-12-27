using GameLeaderboard.Models;

namespace GameLeaderboard.Reports;

public class MostActiveReport : Report
{
    public override string Title => "Most Active Players";

    protected override int Compare(Player a, Player b) =>
        b.TotalHours != a.TotalHours ? b.TotalHours.CompareTo(a.TotalHours) : a.Id.CompareTo(b.Id);

    protected override string FormatValue(Player player) => $"{player.TotalHours:0.0} hours";
}