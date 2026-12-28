using GameLeaderboard.Models;

namespace GameLeaderboard.Algorithms;

public static class SearchAlgorithms
{
    /// <summary>Binary search, O(log n). The list MUST already be sorted by ID.</summary>
    public static T? BinarySearchById<T>(IReadOnlyList<T> sortedById, int id) where T : Entity
    {
        // low and high mark the part of the list still being searched.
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
                // The ID is bigger, so throw away the left half.
                low = middle + 1;
            }
            else
            {
                // The ID is smaller, so throw away the right half.
                high = middle - 1;
            }
        }

        return null; // Not found.
    }

    /// <summary>Linear search, O(n). Checks every item and returns all matches.</summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> items, Predicate<T> matches)
    {
        var found = new List<T>();

        // Usernames are not kept in order, so every player has to be checked.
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