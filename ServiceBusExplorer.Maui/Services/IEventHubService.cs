using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.Services;

public interface IEventHubService
{
    Task<bool> ConnectAsync(string connectionString);
    Task DisconnectAsync();
    bool IsConnected { get; }
    Task<ObservableCollection<EventHubInfo>> GetEventHubsAsync();
    Task<EventHubInfo> CreateEventHubAsync(EventHubInfo eventHubInfo);
    Task DeleteEventHubAsync(string eventHubName);
    Task SendEventAsync(string eventHubName, string eventData, Dictionary<string, object>? properties = null);
    Task<IEnumerable<EventData>> ReceiveEventsAsync(string eventHubName, string consumerGroup = "$Default", int maxEvents = 10);
}

public class EventHubInfo
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int PartitionCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<string> PartitionIds { get; set; } = new();
}

public class EventData
{
    public string Body { get; set; } = string.Empty;
    public Dictionary<string, object> Properties { get; set; } = new();
    public DateTime EnqueuedTimeUtc { get; set; }
    public string PartitionKey { get; set; } = string.Empty;
    public long SequenceNumber { get; set; }
}