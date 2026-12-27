namespace GameLeaderboard.Algorithms;

/// <summary>Strategy pattern: different ways of sorting that can be swapped.</summary>
public interface ISortStrategy<T>
{
    string Name { get; }

    /// <summary>Returns a new sorted list. The original list is not changed.</summary>
    List<T> Sort(IEnumerable<T> items, Comparison<T> comparison);
}