namespace GameLeaderboard.Algorithms;

/// <summary>Merge sort written by hand. O(n log n).</summary>
public class MergeSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "Merge sort (manual)";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison) =>
        MergeSort(items.ToList(), comparison);

    private static List<T> MergeSort(List<T> list, Comparison<T> comparison)
    {
        if (list.Count <= 1)
        {
            return list;
        }

        int middle = list.Count / 2;
        List<T> left = MergeSort(list.GetRange(0, middle), comparison);
        List<T> right = MergeSort(list.GetRange(middle, list.Count - middle), comparison);

        var result = new List<T>(list.Count);
        int l = 0, r = 0;

        while (l < left.Count && r < right.Count)
        {
            result.Add(comparison(left[l], right[r]) <= 0 ? left[l++] : right[r++]);
        }

        result.AddRange(left.GetRange(l, left.Count - l));
        result.AddRange(right.GetRange(r, right.Count - r));
        return result;
    }
}