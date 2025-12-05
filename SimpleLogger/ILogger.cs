namespace SimpleLogger;

public interface ILogger
{
    void Log(LogLevel level, string message);
    void Log(LogLevel level, string message, Exception exception);

    void Info(string message);
    void Warning(string message);
    void Error(string message);
    void Error(string message, Exception exception);

    bool IsEnabled(LogLevel level);
}