using System.Collections.Concurrent;

namespace ServiceBusExplorer.Maui.Services;

public class LogService : ILogService
{
    private readonly ConcurrentQueue<LogEntry> _logs = new();
    private readonly int _maxLogEntries = 1000;

    public event EventHandler<LogEntry>? LogAdded;

    public Task LogInfoAsync(string message)
    {
        return AddLogAsync(LogLevel.Info, message);
    }

    public Task LogWarningAsync(string message)
    {
        return AddLogAsync(LogLevel.Warning, message);
    }

    public Task LogErrorAsync(string message)
    {
        return AddLogAsync(LogLevel.Error, message);
    }

    public Task LogErrorAsync(string message, Exception exception)
    {
        return AddLogAsync(LogLevel.Error, message, exception);
    }

    public Task<IEnumerable<LogEntry>> GetLogsAsync()
    {
        return Task.FromResult(_logs.AsEnumerable());
    }

    public Task ClearLogsAsync()
    {
        while (_logs.TryDequeue(out _)) { }
        return Task.CompletedTask;
    }

    private Task AddLogAsync(LogLevel level, string message, Exception? exception = null)
    {
        var logEntry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Level = level,
            Message = message,
            Exception = exception?.ToString()
        };

        _logs.Enqueue(logEntry);

        // Keep only the latest entries
        while (_logs.Count > _maxLogEntries)
        {
            _logs.TryDequeue(out _);
        }

        LogAdded?.Invoke(this, logEntry);
        return Task.CompletedTask;
    }
}