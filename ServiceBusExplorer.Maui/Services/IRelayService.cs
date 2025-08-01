using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.Services;

public interface IRelayService
{
    Task<bool> ConnectAsync(string connectionString);
    Task DisconnectAsync();
    bool IsConnected { get; }
    Task<ObservableCollection<RelayInfo>> GetRelaysAsync();
}

public class RelayInfo
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string RelayType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool RequiresClientAuthorization { get; set; }
    public bool RequiresTransportSecurity { get; set; }
}