namespace SimpleLogger;

public class ConsoleLogger : SimpleLogger
{
    public ConsoleLogger(string loggerName, LogLevel minimumLevel = LogLevel.Info)
        : base(loggerName, minimumLevel)
    {
    }

    protected override void WriteLogEntry(LogEntry entry)
    {
        var formattedMessage = FormatLogEntry(entry);

        Console.ForegroundColor = GetColorForLevel(entry.Level);
        Console.WriteLine(formattedMessage);
        Console.ResetColor();
    }

    private static ConsoleColor GetColorForLevel(LogLevel level)
    {
        return level switch
        {
            LogLevel.Debug => ConsoleColor.Gray,
            LogLevel.Info => ConsoleColor.White,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            LogLevel.Critical => ConsoleColor.DarkRed,
            _ => ConsoleColor.White
        };
    }
}