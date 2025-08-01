using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.Services;

public interface IServiceBusService
{
    Task<bool> ConnectAsync(string connectionString);
    Task DisconnectAsync();
    bool IsConnected { get; }
    string ConnectionString { get; }
    Task<ObservableCollection<QueueInfo>> GetQueuesAsync();
    Task<ObservableCollection<TopicInfo>> GetTopicsAsync();
    Task<ObservableCollection<SubscriptionInfo>> GetSubscriptionsAsync(string topicName);
    Task<QueueInfo> CreateQueueAsync(QueueInfo queueInfo);
    Task<TopicInfo> CreateTopicAsync(TopicInfo topicInfo);
    Task<SubscriptionInfo> CreateSubscriptionAsync(string topicName, SubscriptionInfo subscriptionInfo);
    Task DeleteQueueAsync(string queueName);
    Task DeleteTopicAsync(string topicName);
    Task DeleteSubscriptionAsync(string topicName, string subscriptionName);
    Task SendMessageAsync(string entityPath, string messageBody, Dictionary<string, object>? properties = null);
    Task<IEnumerable<MessageInfo>> ReceiveMessagesAsync(string entityPath, int maxMessages = 10);
}

public class QueueInfo
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long MessageCount { get; set; }
    public long ActiveMessageCount { get; set; }
    public long DeadLetterMessageCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public TimeSpan DefaultMessageTimeToLive { get; set; }
    public bool RequiresSession { get; set; }
    public bool EnablePartitioning { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class TopicInfo
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public int SubscriptionCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public TimeSpan DefaultMessageTimeToLive { get; set; }
    public bool EnablePartitioning { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class SubscriptionInfo
{
    public string Name { get; set; } = string.Empty;
    public string TopicName { get; set; } = string.Empty;
    public long MessageCount { get; set; }
    public long ActiveMessageCount { get; set; }
    public long DeadLetterMessageCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public TimeSpan DefaultMessageTimeToLive { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class MessageInfo
{
    public string MessageId { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Dictionary<string, object> Properties { get; set; } = new();
    public DateTime EnqueuedTimeUtc { get; set; }
    public string Label { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public int DeliveryCount { get; set; }
}