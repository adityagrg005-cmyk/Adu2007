using GameLeaderboard.Models;
using Xunit;

namespace GameLeaderboard.Tests;

public class PlayerTests
{
    [Fact]
    public void RecordSession_SameGame_AddsHoursAndKeepsBestScore()
    {
        var player = new Player(1, "asha");

        player.RecordSession("Chess", 2, 500);
        player.RecordSession("chess", 3, 100);

        Assert.Single(player.Games);
        Assert.Equal(5, player.TotalHours);
        Assert.Equal(500, player.BestScore);
    }

    [Fact]
    public void RecordSession_NegativeHours_ThrowsError()
    {
        var player = new Player(1, "asha");

        Assert.Throws<ArgumentException>(() => player.RecordSession("Chess", -1, 10));
        Assert.Empty(player.Games);
    }

    [Fact]
    public void NewPlayer_ShortUsername_ThrowsError()
    {
        Assert.Throws<ArgumentException>(() => new Player(1, "ab"));
    }
}