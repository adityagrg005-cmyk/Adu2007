using GameLeaderboard.Algorithms;
using GameLeaderboard.Models;
using Xunit;

namespace GameLeaderboard.Tests;

public class AlgorithmTests
{
    private static List<Player> ThreePlayers() => new()
    {
        new Player(1, "asha"),
        new Player(2, "bikash"),
        new Player(3, "chitra")
    };

    [Fact]
    public void BinarySearch_ExistingId_ReturnsPlayer()
    {
        Player? found = SearchAlgorithms.BinarySearchById(ThreePlayers(), 3);

        Assert.NotNull(found);
        Assert.Equal("chitra", found.Username);
    }

    [Fact]
    public void BinarySearch_MissingId_ReturnsNull()
    {
        Assert.Null(SearchAlgorithms.BinarySearchById(ThreePlayers(), 99));
    }

    [Fact]
    public void MergeSort_Numbers_SortsSmallestFirst()
    {
        var sorter = new MergeSortStrategy<int>();

        List<int> result = sorter.Sort(new[] { 500, 200, 900, 100 }, (a, b) => a.CompareTo(b));

        Assert.Equal(new[] { 100, 200, 500, 900 }, result);
    }
}