using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.Services;

public interface INotificationHubService
{
    Task<bool> ConnectAsync(string connectionString);
    Task DisconnectAsync();
    bool IsConnected { get; }
    Task<ObservableCollection<NotificationHubInfo>> GetNotificationHubsAsync();
}

public class NotificationHubInfo
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long RegistrationCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}