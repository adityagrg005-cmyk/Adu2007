namespace GameLeaderboard.Algorithms;

/// <summary>Merge sort written by hand. O(n log n).</summary>
public class MergeSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "Merge sort (manual)";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison) =>
        MergeSort(items.ToList(), comparison);

    private static List<T> MergeSort(List<T> list, Comparison<T> comparison)
    {
        // A list with 0 or 1 items is already sorted.
        if (list.Count <= 1)
        {
            return list;
        }

        // Split the list in two and sort each half.
        int middle = list.Count / 2;
        List<T> left = MergeSort(list.GetRange(0, middle), comparison);
        List<T> right = MergeSort(list.GetRange(middle, list.Count - middle), comparison);

        var result = new List<T>(list.Count);
        int l = 0, r = 0;

        // Merge: take whichever front item should come first.
        while (l < left.Count && r < right.Count)
        {
            result.Add(comparison(left[l], right[r]) <= 0 ? left[l++] : right[r++]);
        }

        // Add what is left over from either half.
        result.AddRange(left.GetRange(l, left.Count - l));
        result.AddRange(right.GetRange(r, right.Count - r));
        return result;
    }
}