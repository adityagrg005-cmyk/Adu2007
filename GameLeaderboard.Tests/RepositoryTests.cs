using GameLeaderboard.Data;
using GameLeaderboard.Models;
using Xunit;

namespace GameLeaderboard.Tests;

public class RepositoryTests : IDisposable
{
    // Each test gets its own temporary folder, so real data is never touched.
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private string DataFile => Path.Combine(_folder, "players.json");

    public RepositoryTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void SaveThenLoad_KeepsPlayerStats()
    {
        var first = new JsonPlayerRepository(DataFile, new FakeLogger());
        var player = new Player(1, "asha");
        player.RecordSession("Chess", 2, 500);
        first.Add(player);
        first.Save();

        var second = new JsonPlayerRepository(DataFile, new FakeLogger());
        second.Load();

        Player loaded = Assert.Single(second.GetAll());
        Assert.Equal("asha", loaded.Username);
        Assert.Equal(500, loaded.BestScore);
    }

    [Fact]
    public void Load_DamagedFile_GivesEmptyListAndBackup()
    {
        File.WriteAllText(DataFile, "{broken");
        var repository = new JsonPlayerRepository(DataFile, new FakeLogger());

        repository.Load();

        Assert.Empty(repository.GetAll());
        Assert.NotNull(repository.LoadWarning);
        Assert.Single(Directory.GetFiles(_folder, "*.bak"));
    }

    [Fact]
    public void Load_SameGameTwice_SkipsThatPlayer()
    {
        // asha has the same game twice ("Chess" and "chess"). bikash is fine.
        File.WriteAllText(DataFile, """
            [
              { "Id": 1, "Username": "asha", "Games": [
                { "Title": "Chess", "HoursPlayed": 2, "HighScore": 500 },
                { "Title": "chess", "HoursPlayed": 3, "HighScore": 100 } ] },
              { "Id": 2, "Username": "bikash", "Games": [
                { "Title": "Ludo", "HoursPlayed": 4, "HighScore": 50 } ] }
            ]
            """);
        var repository = new JsonPlayerRepository(DataFile, new FakeLogger());

        repository.Load();

        Player loaded = Assert.Single(repository.GetAll());
        Assert.Equal("bikash", loaded.Username);
        Assert.NotNull(repository.LoadWarning);
    }
}