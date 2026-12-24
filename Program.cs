using GameLeaderboard.Algorithms;
using GameLeaderboard.Data;
using GameLeaderboard.Logging;
using GameLeaderboard.Models;
using GameLeaderboard.Services;
using GameLeaderboard.UI;
using System.Numerics;

// Program.cs only creates the objects and starts the menu.
string dataFolder = Path.Combine(AppContext.BaseDirectory, "data");

ILogger logger = FileLogger.Instance;
var repository = new JsonPlayerRepository(Path.Combine(dataFolder, "players.json"), logger);

try
{
    repository.Load();
}
catch (DataAccessException ex)
{
    // Stop here, so that we never overwrite a file we could not read.
    Console.WriteLine(ex.Message);
    return;
}

if (repository.LoadWarning is not null)
{
    Console.WriteLine($"WARNING: {repository.LoadWarning}");
}

var service = new PlayerService(repository, new MergeSortStrategy<Player>(), logger);
new ConsoleMenu(service, Path.Combine(dataFolder, "reports"), logger).Run();