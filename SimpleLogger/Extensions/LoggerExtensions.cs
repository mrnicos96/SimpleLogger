namespace SimpleLogger.Extensions;

public static class LoggerExtensions
{
    public static void Debug(this ILogger logger, string message)
    {
        logger.Log(LogLevel.Debug, message);
    }

    public static void Critical(this ILogger logger, string message)
    {
        logger.Log(LogLevel.Critical, message);
    }

    public static void Critical(this ILogger logger, string message, Exception exception)
    {
        logger.Log(LogLevel.Critical, message, exception);
    }

    public static IDisposable BeginScope(this ILogger logger, string scopeName)
    {
        return new LoggerScope(logger, scopeName);
    }

    private class LoggerScope : IDisposable
    {
        private readonly ILogger _logger;
        private readonly string _scopeName;
        private readonly DateTime _startTime;

        public LoggerScope(ILogger logger, string scopeName)
        {
            _logger = logger;
            _scopeName = scopeName;
            _startTime = DateTime.Now;
            _logger.Info($"Starting scope: {scopeName}");
        }

        public void Dispose()
        {
            var duration = DateTime.Now - _startTime;
            _logger.Info($"Completed scope: {_scopeName} (took {duration.TotalMilliseconds}ms)");
        }
    }
}