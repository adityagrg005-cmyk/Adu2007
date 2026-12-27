using System.Globalization;

namespace GameLeaderboard.UI;

/// <summary>Reads and checks what the user types. A blank line cancels.</summary>
public static class InputReader
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        // null means the input was closed (Ctrl+Z).
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    public static string ReadText(string prompt)
    {
        string text = ReadLine(prompt);
        return text.Length > 0 ? text : throw new OperationCanceledException();
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number (0 or more).");
        }
    }

    public static double ReadHours(string prompt)
    {
        while (true)
        {
            if (double.TryParse(ReadText(prompt), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && double.IsFinite(value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a number such as 2 or 1.5.");
        }
    }
}