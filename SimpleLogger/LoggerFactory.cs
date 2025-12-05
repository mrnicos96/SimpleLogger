namespace SimpleLogger;

public static class LoggerFactory
{
    public static ILogger CreateFileLogger(
        string name,
        string filePath = "logs/app.log",
        LogLevel minimumLevel = LogLevel.Info)
    {
        return new FileLogger(name, filePath, minimumLevel);
    }

    public static ILogger CreateConsoleLogger(
        string name,
        LogLevel minimumLevel = LogLevel.Info)
    {
        return new ConsoleLogger(name, minimumLevel);
    }

    public static ILogger CreateCompositeLogger(
        string name,
        params ILogger[] loggers)
    {
        return new CompositeLogger(name, loggers);
    }
}

public class CompositeLogger : SimpleLogger
{
    private readonly ILogger[] _loggers;

    public CompositeLogger(string loggerName, ILogger[] loggers, LogLevel minimumLevel = LogLevel.Info)
        : base(loggerName, minimumLevel)
    {
        _loggers = loggers;
    }

    protected override void WriteLogEntry(LogEntry entry)
    {
        foreach (var logger in _loggers)
        {
            if (logger.IsEnabled(entry.Level))
            {
                logger.Log(entry.Level, entry.Message);
            }
        }
    }
}