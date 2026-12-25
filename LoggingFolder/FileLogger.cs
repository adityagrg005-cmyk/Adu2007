namespace GameLeaderboard.Logging;

/// <summary>Writes log lines to a TXT file. Singleton: one logger for the whole program.</summary>
public sealed class FileLogger : ILogger
{
    private static readonly Lazy<FileLogger> _instance =
        new(() => new FileLogger(Path.Combine(AppContext.BaseDirectory, "data", "log.txt")));

    public static FileLogger Instance => _instance.Value;

    private readonly string _path;

    private FileLogger(string path) => _path = path;

    public void Info(string message) => Write("INFO", message);

    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem must not crash the program.
            Console.WriteLine($"(Could not write to the log: {ex.Message})");
        }
    }
}