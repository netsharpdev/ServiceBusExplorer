using System.Collections.ObjectModel;
using Microsoft.ServiceBus;
using Microsoft.ServiceBus.Messaging;

namespace ServiceBusExplorer.Maui.Services;

public class ServiceBusService : IServiceBusService
{
    private NamespaceManager? _namespaceManager;
    private MessagingFactory? _messagingFactory;
    private string _connectionString = string.Empty;

    public bool IsConnected => _namespaceManager != null && _messagingFactory != null;
    public string ConnectionString => _connectionString;

    public async Task<bool> ConnectAsync(string connectionString)
    {
        try
        {
            _connectionString = connectionString;
            _namespaceManager = NamespaceManager.CreateFromConnectionString(connectionString);
            _messagingFactory = MessagingFactory.CreateFromConnectionString(connectionString);

            // Test the connection by getting namespace info
            var namespaceInfo = await _namespaceManager.GetNamespaceAsync();
            return true;
        }
        catch (Exception)
        {
            _namespaceManager = null;
            _messagingFactory = null;
            _connectionString = string.Empty;
            return false;
        }
    }

    public async Task DisconnectAsync()
    {
        if (_messagingFactory != null)
        {
            await _messagingFactory.CloseAsync();
            _messagingFactory = null;
        }
        _namespaceManager = null;
        _connectionString = string.Empty;
    }

    public async Task<ObservableCollection<QueueInfo>> GetQueuesAsync()
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var queues = await _namespaceManager.GetQueuesAsync();
        var queueInfos = new ObservableCollection<QueueInfo>();

        foreach (var queue in queues)
        {
            queueInfos.Add(new QueueInfo
            {
                Name = queue.Path,
                Path = queue.Path,
                MessageCount = queue.MessageCount,
                ActiveMessageCount = queue.MessageCountDetails.ActiveMessageCount,
                DeadLetterMessageCount = queue.MessageCountDetails.DeadLetterMessageCount,
                CreatedAt = queue.CreatedAt,
                UpdatedAt = queue.UpdatedAt,
                DefaultMessageTimeToLive = queue.DefaultMessageTimeToLive,
                RequiresSession = queue.RequiresSession,
                EnablePartitioning = queue.EnablePartitioning,
                Status = queue.Status.ToString()
            });
        }

        return queueInfos;
    }

    public async Task<ObservableCollection<TopicInfo>> GetTopicsAsync()
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var topics = await _namespaceManager.GetTopicsAsync();
        var topicInfos = new ObservableCollection<TopicInfo>();

        foreach (var topic in topics)
        {
            topicInfos.Add(new TopicInfo
            {
                Name = topic.Path,
                Path = topic.Path,
                SubscriptionCount = topic.SubscriptionCount,
                CreatedAt = topic.CreatedAt,
                UpdatedAt = topic.UpdatedAt,
                DefaultMessageTimeToLive = topic.DefaultMessageTimeToLive,
                EnablePartitioning = topic.EnablePartitioning,
                Status = topic.Status.ToString()
            });
        }

        return topicInfos;
    }

    public async Task<ObservableCollection<SubscriptionInfo>> GetSubscriptionsAsync(string topicName)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var subscriptions = await _namespaceManager.GetSubscriptionsAsync(topicName);
        var subscriptionInfos = new ObservableCollection<SubscriptionInfo>();

        foreach (var subscription in subscriptions)
        {
            subscriptionInfos.Add(new SubscriptionInfo
            {
                Name = subscription.Name,
                TopicName = subscription.TopicPath,
                MessageCount = subscription.MessageCount,
                ActiveMessageCount = subscription.MessageCountDetails.ActiveMessageCount,
                DeadLetterMessageCount = subscription.MessageCountDetails.DeadLetterMessageCount,
                CreatedAt = subscription.CreatedAt,
                UpdatedAt = subscription.UpdatedAt,
                DefaultMessageTimeToLive = subscription.DefaultMessageTimeToLive,
                Status = subscription.Status.ToString()
            });
        }

        return subscriptionInfos;
    }

    public async Task<QueueInfo> CreateQueueAsync(QueueInfo queueInfo)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var queueDescription = new QueueDescription(queueInfo.Path)
        {
            DefaultMessageTimeToLive = queueInfo.DefaultMessageTimeToLive,
            RequiresSession = queueInfo.RequiresSession,
            EnablePartitioning = queueInfo.EnablePartitioning
        };

        var createdQueue = await _namespaceManager.CreateQueueAsync(queueDescription);
        
        return new QueueInfo
        {
            Name = createdQueue.Path,
            Path = createdQueue.Path,
            MessageCount = createdQueue.MessageCount,
            ActiveMessageCount = createdQueue.MessageCountDetails.ActiveMessageCount,
            DeadLetterMessageCount = createdQueue.MessageCountDetails.DeadLetterMessageCount,
            CreatedAt = createdQueue.CreatedAt,
            UpdatedAt = createdQueue.UpdatedAt,
            DefaultMessageTimeToLive = createdQueue.DefaultMessageTimeToLive,
            RequiresSession = createdQueue.RequiresSession,
            EnablePartitioning = createdQueue.EnablePartitioning,
            Status = createdQueue.Status.ToString()
        };
    }

    public async Task<TopicInfo> CreateTopicAsync(TopicInfo topicInfo)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var topicDescription = new TopicDescription(topicInfo.Path)
        {
            DefaultMessageTimeToLive = topicInfo.DefaultMessageTimeToLive,
            EnablePartitioning = topicInfo.EnablePartitioning
        };

        var createdTopic = await _namespaceManager.CreateTopicAsync(topicDescription);
        
        return new TopicInfo
        {
            Name = createdTopic.Path,
            Path = createdTopic.Path,
            SubscriptionCount = createdTopic.SubscriptionCount,
            CreatedAt = createdTopic.CreatedAt,
            UpdatedAt = createdTopic.UpdatedAt,
            DefaultMessageTimeToLive = createdTopic.DefaultMessageTimeToLive,
            EnablePartitioning = createdTopic.EnablePartitioning,
            Status = createdTopic.Status.ToString()
        };
    }

    public async Task<SubscriptionInfo> CreateSubscriptionAsync(string topicName, SubscriptionInfo subscriptionInfo)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var subscriptionDescription = new SubscriptionDescription(topicName, subscriptionInfo.Name)
        {
            DefaultMessageTimeToLive = subscriptionInfo.DefaultMessageTimeToLive
        };

        var createdSubscription = await _namespaceManager.CreateSubscriptionAsync(subscriptionDescription);
        
        return new SubscriptionInfo
        {
            Name = createdSubscription.Name,
            TopicName = createdSubscription.TopicPath,
            MessageCount = createdSubscription.MessageCount,
            ActiveMessageCount = createdSubscription.MessageCountDetails.ActiveMessageCount,
            DeadLetterMessageCount = createdSubscription.MessageCountDetails.DeadLetterMessageCount,
            CreatedAt = createdSubscription.CreatedAt,
            UpdatedAt = createdSubscription.UpdatedAt,
            DefaultMessageTimeToLive = createdSubscription.DefaultMessageTimeToLive,
            Status = createdSubscription.Status.ToString()
        };
    }

    public async Task DeleteQueueAsync(string queueName)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        await _namespaceManager.DeleteQueueAsync(queueName);
    }

    public async Task DeleteTopicAsync(string topicName)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        await _namespaceManager.DeleteTopicAsync(topicName);
    }

    public async Task DeleteSubscriptionAsync(string topicName, string subscriptionName)
    {
        if (_namespaceManager == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        await _namespaceManager.DeleteSubscriptionAsync(topicName, subscriptionName);
    }

    public async Task SendMessageAsync(string entityPath, string messageBody, Dictionary<string, object>? properties = null)
    {
        if (_messagingFactory == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var sender = await _messagingFactory.CreateMessageSenderAsync(entityPath);
        var message = new BrokeredMessage(messageBody);

        if (properties != null)
        {
            foreach (var prop in properties)
            {
                message.Properties[prop.Key] = prop.Value;
            }
        }

        await sender.SendAsync(message);
        await sender.CloseAsync();
    }

    public async Task<IEnumerable<MessageInfo>> ReceiveMessagesAsync(string entityPath, int maxMessages = 10)
    {
        if (_messagingFactory == null)
            throw new InvalidOperationException("Not connected to Service Bus");

        var receiver = await _messagingFactory.CreateMessageReceiverAsync(entityPath, ReceiveMode.PeekLock);
        var messages = await receiver.ReceiveBatchAsync(maxMessages, TimeSpan.FromSeconds(5));
        var messageInfos = new List<MessageInfo>();

        foreach (var message in messages)
        {
            messageInfos.Add(new MessageInfo
            {
                MessageId = message.MessageId,
                Body = message.GetBody<string>(),
                Properties = message.Properties.ToDictionary(p => p.Key, p => p.Value),
                EnqueuedTimeUtc = message.EnqueuedTimeUtc,
                Label = message.Label ?? string.Empty,
                ContentType = message.ContentType ?? string.Empty,
                DeliveryCount = message.DeliveryCount
            });
        }

        await receiver.CloseAsync();
        return messageInfos;
    }
}