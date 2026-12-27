namespace GameLeaderboard.Algorithms;

/// <summary>The .NET List.Sort method, used to compare with our own merge sort.</summary>
public class BuiltInSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "List.Sort (built in)";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        List<T> list = items.ToList();
        list.Sort(comparison);
        return list;
    }
}