using System.Text;
using GameLeaderboard.Algorithms;
using GameLeaderboard.Models;

namespace GameLeaderboard.Reports;

/// <summary>Template Method pattern: Generate() fixes the steps, child classes fill in the details.</summary>
public abstract class Report
{
    public abstract string Title { get; }

    protected abstract int Compare(Player a, Player b);

    protected abstract string FormatValue(Player player);

    public string Generate(IEnumerable<Player> players, ISortStrategy<Player> sorter, int top = 10)
    {
        List<Player> ranked = sorter.Sort(players.Where(p => p.Games.Count > 0), Compare);

        var text = new StringBuilder();
        text.AppendLine($"{Title} - {DateTime.Now:yyyy-MM-dd HH:mm}");
        text.AppendLine(new string('-', 50));

        if (ranked.Count == 0)
        {
            text.AppendLine("No game statistics recorded yet.");
        }

        for (int i = 0; i < ranked.Count && i < top; i++)
        {
            text.AppendLine($"{i + 1,3}. {ranked[i].Username,-20} {FormatValue(ranked[i])}");
        }

        return text.ToString();
    }
}