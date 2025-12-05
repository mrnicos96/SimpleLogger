using System.Diagnostics;

namespace SimpleLogger;

public abstract class SimpleLogger : ILogger
{
    private readonly LogLevel _minimumLevel;
    private readonly string _loggerName;

    protected SimpleLogger(string loggerName, LogLevel minimumLevel = LogLevel.Info)
    {
        _loggerName = loggerName;
        _minimumLevel = minimumLevel;
    }

    public bool IsEnabled(LogLevel level) => level >= _minimumLevel;

    public void Log(LogLevel level, string message)
    {
        if (!IsEnabled(level)) return;

        var logEntry = CreateLogEntry(level, message);
        WriteLogEntry(logEntry);
    }

    public void Log(LogLevel level, string message, Exception exception)
    {
        if (!IsEnabled(level)) return;

        var fullMessage = $"{message}{Environment.NewLine}Exception: {exception}";
        var logEntry = CreateLogEntry(level, fullMessage);
        WriteLogEntry(logEntry);
    }

    public void Info(string message) => Log(LogLevel.Info, message);
    public void Warning(string message) => Log(LogLevel.Warning, message);
    public void Error(string message) => Log(LogLevel.Error, message);
    public void Error(string message, Exception exception) => Log(LogLevel.Error, message, exception);

    private LogEntry CreateLogEntry(LogLevel level, string message)
    {
        return new LogEntry
        {
            Timestamp = DateTime.Now,
            Level = level,
            Message = message,
            LoggerName = _loggerName,
            ThreadId = Environment.CurrentManagedThreadId
        };
    }

    protected abstract void WriteLogEntry(LogEntry entry);

    protected virtual string FormatLogEntry(LogEntry entry)
    {
        return $"{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{entry.Level}] [{entry.LoggerName}] (Thread:{entry.ThreadId}) {entry.Message}";
    }

    protected class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; } = string.Empty;
        public string LoggerName { get; set; } = string.Empty;
        public int ThreadId { get; set; }
    }
}