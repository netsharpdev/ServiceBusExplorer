using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.Services;

public class NotificationHubService : INotificationHubService
{
    private string _connectionString = string.Empty;

    public bool IsConnected => !string.IsNullOrEmpty(_connectionString);

    public Task<bool> ConnectAsync(string connectionString)
    {
        _connectionString = connectionString;
        return Task.FromResult(true);
    }

    public Task DisconnectAsync()
    {
        _connectionString = string.Empty;
        return Task.CompletedTask;
    }

    public Task<ObservableCollection<NotificationHubInfo>> GetNotificationHubsAsync()
    {
        // TODO: Implement actual Notification Hub discovery
        return Task.FromResult(new ObservableCollection<NotificationHubInfo>());
    }
}