using GameLeaderboard.Logging;

namespace GameLeaderboard.Tests;

// A logger that writes nothing, so tests do not touch the real log file.
public class FakeLogger : ILogger
{
    public void Info(string message) { }
    public void Error(string message) { }
}