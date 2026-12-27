using GameLeaderboard.Models;

namespace GameLeaderboard.Algorithms;

public static class SearchAlgorithms
{
    /// <summary>Binary search, O(log n). The list MUST already be sorted by ID.</summary>
    public static T? BinarySearchById<T>(IReadOnlyList<T> sortedById, int id) where T : Entity
    {
        int low = 0;
        int high = sortedById.Count - 1;

        while (low <= high)
        {
            int middle = low + (high - low) / 2;

            if (sortedById[middle].Id == id)
            {
                return sortedById[middle];
            }

            if (sortedById[middle].Id < id)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return null;
    }

    /// <summary>Linear search, O(n). Checks every item and returns all matches.</summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> items, Predicate<T> matches)
    {
        var found = new List<T>();

        foreach (T item in items)
        {
            if (matches(item))
            {
                found.Add(item);
            }
        }

        return found;
    }
}