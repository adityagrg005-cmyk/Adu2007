using GameLeaderboard.Models;

namespace GameLeaderboard.Reports;

public class TopScoreReport : Report
{
    public override string Title => "Top Scores";

    protected override int Compare(Player a, Player b) =>
        b.BestScore != a.BestScore ? b.BestScore.CompareTo(a.BestScore) : a.Id.CompareTo(b.Id);

    protected override string FormatValue(Player player) => $"{player.BestScore} points";
}