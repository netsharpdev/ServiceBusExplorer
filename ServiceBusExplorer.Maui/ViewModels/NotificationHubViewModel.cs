using CommunityToolkit.Mvvm.ComponentModel;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class NotificationHubViewModel : ObservableObject
{
    private readonly INotificationHubService _notificationHubService;
    private readonly ILogService _logService;

    public NotificationHubViewModel(INotificationHubService notificationHubService, ILogService logService)
    {
        _notificationHubService = notificationHubService;
        _logService = logService;
    }
}