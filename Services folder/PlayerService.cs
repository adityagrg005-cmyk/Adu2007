using GameLeaderboard.Algorithms;
using GameLeaderboard.Data;
using GameLeaderboard.Logging;
using GameLeaderboard.Models;
using GameLeaderboard.Reports;

namespace GameLeaderboard.Services;

/// <summary>The rules of the system. It has no Console code.</summary>
public class PlayerService
{
    private readonly IRepository<Player> _repository;
    private readonly ISortStrategy<Player> _defaultSorter;
    private readonly ILogger _logger;

    public PlayerService(IRepository<Player> repository, ISortStrategy<Player> defaultSorter, ILogger logger)
    {
        _repository = repository;
        _defaultSorter = defaultSorter;
        _logger = logger;
    }

    public IReadOnlyList<Player> GetAll() => _repository.GetAll();

    public Player AddPlayer(string username)
    {
        if (GetAll().Any(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"The username '{username}' is already taken.");
        }

        int nextId = GetAll().Count == 0 ? 1 : GetAll().Max(p => p.Id) + 1;
        var player = new Player(nextId, username);

        _repository.Add(player);
        _repository.Save();
        _logger.Info($"Added player #{player.Id} {player.Username}.");
        return player;
    }

    public void RecordSession(int id, string title, double hours, int score)
    {
        Player player = GetRequired(id);
        player.RecordSession(title, hours, score);
        _repository.Save();
        _logger.Info($"Player #{id}: session on '{title.Trim()}', {hours} hours, score {score}.");
    }

    public void CorrectStats(int id, string title, double hours, int score)
    {
        Player player = GetRequired(id);
        GameRecord game = player.FindGame(title)
            ?? throw new InvalidOperationException($"{player.Username} has no stats for '{title}'.");

        game.SetStats(hours, score);
        _repository.Save();
        _logger.Info($"Player #{id}: corrected '{game.Title}' to {hours} hours, score {score}.");
    }

    public Player? FindById(int id) => SearchAlgorithms.BinarySearchById(GetAll(), id);

    public List<Player> SearchByUsername(string text) =>
        SearchAlgorithms.LinearSearch(GetAll(),
            p => p.Username.Contains(text, StringComparison.OrdinalIgnoreCase));

    public List<Player> Sort(Comparison<Player> comparison, ISortStrategy<Player> sorter) =>
        sorter.Sort(GetAll(), comparison);

    public string CreateReport(Report report)
    {
        string text = report.Generate(GetAll(), _defaultSorter);
        _logger.Info($"Created report: {report.Title}.");
        return text;
    }

    public IEnumerable<GameSummary> GetGameLibrary()
    {
        var library = new SortedDictionary<string, GameSummary>(StringComparer.OrdinalIgnoreCase);

        foreach (GameRecord game in GetAll().SelectMany(p => p.Games))
        {
            GameSummary current = library.GetValueOrDefault(game.Title)
                ?? new GameSummary(game.Title, 0, 0, 0);

            library[game.Title] = current with
            {
                Players = current.Players + 1,
                TotalHours = current.TotalHours + game.HoursPlayed,
                TopScore = Math.Max(current.TopScore, game.HighScore)
            };
        }

        return library.Values;
    }

    private Player GetRequired(int id) =>
        FindById(id) ?? throw new InvalidOperationException($"No player with ID {id}.");
}