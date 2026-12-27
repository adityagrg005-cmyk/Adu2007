using System.Diagnostics;
using GameLeaderboard.Algorithms;
using GameLeaderboard.Data;
using GameLeaderboard.Logging;
using GameLeaderboard.Models;
using GameLeaderboard.Reports;
using GameLeaderboard.Services;

namespace GameLeaderboard.UI;

public class ConsoleMenu
{
    private readonly PlayerService _service;
    private readonly string _reportFolder;
    private readonly ILogger _logger;

    public ConsoleMenu(PlayerService service, string reportFolder, ILogger logger)
    {
        _service = service;
        _reportFolder = reportFolder;
        _logger = logger;
    }

    public void Run()
    {
        _logger.Info("Program started.");
        bool running = true;

        while (running)
        {
            ShowMenu();

            try
            {
                switch (InputReader.ReadLine("Choose an option: "))
                {
                    case "1": AddPlayer(); break;
                    case "2": RecordSession(); break;
                    case "3": CorrectStats(); break;
                    case "4": SearchById(); break;
                    case "5": SearchByUsername(); break;
                    case "6": SortPlayers(); break;
                    case "7": ShowReport(new TopScoreReport()); break;
                    case "8": ShowReport(new MostActiveReport()); break;
                    case "9": ShowGameLibrary(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Unknown option."); break;
                }
            }
            catch (EndOfStreamException)
            {
                running = false;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Cancelled.");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or DataAccessException)
            {
                Console.WriteLine($"Error: {ex.Message}");
                _logger.Error(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something unexpected went wrong. See the log file.");
                _logger.Error(ex.ToString());
            }
        }

        _logger.Info("Program closed.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Game Library & Player Stats Manager ===");
        Console.WriteLine("1. Add player");
        Console.WriteLine("2. Record play session");
        Console.WriteLine("3. Correct a game's stats");
        Console.WriteLine("4. Search by ID (binary search)");
        Console.WriteLine("5. Search by username (linear search)");
        Console.WriteLine("6. List and sort players");
        Console.WriteLine("7. Report: top scores");
        Console.WriteLine("8. Report: most active players");
        Console.WriteLine("9. Game library");
        Console.WriteLine("0. Exit");
        Console.WriteLine("(Press Enter on an empty line to cancel a question.)");
    }

    private void AddPlayer()
    {
        Player player = _service.AddPlayer(InputReader.ReadText("Username: "));
        Console.WriteLine($"Added {player.Username} with ID {player.Id}.");
    }

    private void RecordSession()
    {
        int id = InputReader.ReadInt("Player ID: ");
        string title = InputReader.ReadText("Game title: ");
        double hours = InputReader.ReadHours("Hours played this session: ");
        int score = InputReader.ReadInt("Score: ");

        _service.RecordSession(id, title, hours, score);
        Console.WriteLine("Session saved.");
    }

    private void CorrectStats()
    {
        int id = InputReader.ReadInt("Player ID: ");
        string title = InputReader.ReadText("Game title: ");
        double hours = InputReader.ReadHours("Correct TOTAL hours: ");
        int score = InputReader.ReadInt("Correct high score: ");

        _service.CorrectStats(id, title, hours, score);
        Console.WriteLine("Stats corrected.");
    }

    private void SearchById()
    {
        Player? player = _service.FindById(InputReader.ReadInt("Player ID: "));

        if (player is null)
        {
            Console.WriteLine("Player not found.");
            return;
        }

        ShowDetails(player);
    }

    private void SearchByUsername()
    {
        List<Player> found = _service.SearchByUsername(InputReader.ReadText("Username (or part of it): "));

        if (found.Count == 0)
        {
            Console.WriteLine("Player not found.");
        }

        found.ForEach(ShowDetails);
    }

    private void SortPlayers()
    {
        string field = InputReader.ReadText("Sort by 1) username  2) total hours  3) best score: ");
        Comparison<Player>? comparison = field switch
        {
            "1" => (a, b) => string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase),
            "2" => (a, b) => b.TotalHours != a.TotalHours ? b.TotalHours.CompareTo(a.TotalHours) : a.Id.CompareTo(b.Id),
            "3" => (a, b) => b.BestScore != a.BestScore ? b.BestScore.CompareTo(a.BestScore) : a.Id.CompareTo(b.Id),
            _ => null
        };

        string choice = InputReader.ReadText("Algorithm 1) merge sort  2) built in: ");
        ISortStrategy<Player>? sorter = choice switch
        {
            "1" => new MergeSortStrategy<Player>(),
            "2" => new BuiltInSortStrategy<Player>(),
            _ => null
        };

        if (comparison is null || sorter is null)
        {
            Console.WriteLine("Unknown option.");
            return;
        }

        var timer = Stopwatch.StartNew();
        List<Player> sorted = _service.Sort(comparison, sorter);
        timer.Stop();

        sorted.ForEach(p => Console.WriteLine(p.Describe()));
        Console.WriteLine($"{sorted.Count} player(s) sorted with {sorter.Name} in {timer.Elapsed.TotalMilliseconds:0.000} ms.");
    }

    private void ShowReport(Report report)
    {
        string text = _service.CreateReport(report);
        Console.WriteLine();
        Console.Write(text);

        if (!InputReader.ReadLine("Save this report to a file? (y/n): ").Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            Directory.CreateDirectory(_reportFolder);
            string path = Path.Combine(_reportFolder, $"{report.GetType().Name}-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
            File.WriteAllText(path, text);
            Console.WriteLine($"Saved to {path}");
            _logger.Info($"Saved report to {path}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Could not save the report.");
            _logger.Error($"Could not save report: {ex.Message}");
        }
    }

    private void ShowGameLibrary()
    {
        List<GameSummary> games = _service.GetGameLibrary().ToList();

        if (games.Count == 0)
        {
            Console.WriteLine("No games recorded yet.");
        }

        foreach (GameSummary game in games)
        {
            Console.WriteLine($"{game.Title,-40} Players: {game.Players,3}  Hours: {game.TotalHours,8:0.0}  Top score: {game.TopScore}");
        }
    }

    private static void ShowDetails(Player player)
    {
        Console.WriteLine(player.Describe());

        foreach (GameRecord game in player.Games)
        {
            Console.WriteLine($"      {game.Title}: {game.HoursPlayed:0.0} hours, high score {game.HighScore}");
        }
    }
}