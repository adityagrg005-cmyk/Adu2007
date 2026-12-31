using System.Text.Json;
using GameLeaderboard.Logging;
using GameLeaderboard.Models;

namespace GameLeaderboard.Data;

public class JsonPlayerRepository : IRepository<Player>
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _path;
    private readonly ILogger _logger;
    private readonly List<Player> _players = new();

    /// <summary>Set when the file had bad data, so the menu can tell the user.</summary>
    public string? LoadWarning { get; private set; }

    public JsonPlayerRepository(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }

    public IReadOnlyList<Player> GetAll() => _players;

    public void Add(Player item)
    {
        _players.Add(item);
        _players.Sort((a, b) => a.Id.CompareTo(b.Id));
    }

    public void Load()
    {
        _players.Clear();
        LoadWarning = null;

        try
        {
            if (!File.Exists(_path))
            {
                _logger.Info("No data file yet. Starting with an empty list.");
                return;
            }

            string json = File.ReadAllText(_path);
            List<Player?>? loaded;

            try
            {
                loaded = JsonSerializer.Deserialize<List<Player?>>(json, Options);
            }
            catch (JsonException ex)
            {
                _logger.Error($"Data file is not valid JSON: {ex.Message}");
                loaded = null;
            }

            if (loaded is null)
            {
                BackUp("The data file was damaged.");
                return;
            }

            int skipped = 0;
            foreach (Player? player in loaded)
            {
                if (player is not null && IsValid(player))
                {
                    Add(player);
                }
                else
                {
                    skipped++;
                }
            }

            if (skipped > 0)
            {
                BackUp($"{skipped} bad record(s) were skipped.");
            }

            _logger.Info($"Loaded {_players.Count} player(s).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not read data file: {ex.Message}");
            throw new DataAccessException($"Could not read {_path}. Close any program using it and try again.", ex);
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);

            // Write to a temporary file first, so a crash cannot leave half a file.
            string tempPath = _path + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(_players, Options));
            File.Move(tempPath, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save data file: {ex.Message}");
            throw new DataAccessException("Could not save the data. The change is only in memory for now.", ex);
        }
    }

    private bool IsValid(Player player) =>
        player.Id > 0
        && Player.IsValidUsername(player.Username)
        && _players.All(p => p.Id != player.Id
                             && !p.Username.Equals(player.Username, StringComparison.OrdinalIgnoreCase))
        && player.Games.All(g => g is not null
                                 && !string.IsNullOrWhiteSpace(g.Title)
                                 && GameRecord.AreValidStats(g.HoursPlayed, g.HighScore))
        && player.Games.Select(g => g.Title)
                       .Distinct(StringComparer.OrdinalIgnoreCase)
                       .Count() == player.Games.Count;

    private void BackUp(string reason)
    {
        string backupPath = $"{_path}.{DateTime.Now:yyyyMMdd-HHmmss-fff}.bak";
        File.Copy(_path, backupPath, overwrite: true);
        LoadWarning = $"{reason} A copy was saved as {Path.GetFileName(backupPath)}.";
        _logger.Error(LoadWarning);
    }
}