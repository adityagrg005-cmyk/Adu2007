namespace GameLeaderboard.Data;

/// <summary>Raised when the data file cannot be read or written.</summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception inner) : base(message, inner) { }
}