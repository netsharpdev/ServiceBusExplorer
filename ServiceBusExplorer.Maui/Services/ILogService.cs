namespace ServiceBusExplorer.Maui.Services;

public interface ILogService
{
    Task LogInfoAsync(string message);
    Task LogWarningAsync(string message);
    Task LogErrorAsync(string message);
    Task LogErrorAsync(string message, Exception exception);
    Task<IEnumerable<LogEntry>> GetLogsAsync();
    Task ClearLogsAsync();
    event EventHandler<LogEntry>? LogAdded;
}

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public LogLevel Level { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Exception { get; set; }
}

public enum LogLevel
{
    Info,
    Warning,
    Error
}