using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceBusService _serviceBusService;
    private readonly ILogService _logService;

    public MainViewModel(IServiceBusService serviceBusService, ILogService logService)
    {
        _serviceBusService = serviceBusService;
        _logService = logService;
    }

    [ObservableProperty]
    private bool isConnected;

    [ObservableProperty]
    private string connectionStatus = "Not Connected";

    [RelayCommand]
    private async Task ConnectAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("//ConnectionPage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to connection page: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ViewQueuesAsync()
    {
        try
        {
            if (!IsConnected)
            {
                await Shell.Current.DisplayAlert("Not Connected", "Please connect to a Service Bus namespace first.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("//QueuePage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to queues page: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ViewTopicsAsync()
    {
        try
        {
            if (!IsConnected)
            {
                await Shell.Current.DisplayAlert("Not Connected", "Please connect to a Service Bus namespace first.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("//TopicPage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to topics page: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ViewEventHubsAsync()
    {
        try
        {
            if (!IsConnected)
            {
                await Shell.Current.DisplayAlert("Not Connected", "Please connect to an Event Hub namespace first.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("//EventHubPage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to event hubs page: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ViewNotificationHubsAsync()
    {
        try
        {
            if (!IsConnected)
            {
                await Shell.Current.DisplayAlert("Not Connected", "Please connect to a Notification Hub namespace first.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("//NotificationHubPage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to notification hubs page: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ViewRelayServicesAsync()
    {
        try
        {
            if (!IsConnected)
            {
                await Shell.Current.DisplayAlert("Not Connected", "Please connect to a Relay namespace first.", "OK");
                return;
            }
            await Shell.Current.GoToAsync("//RelayPage");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error navigating to relay services page: {ex.Message}");
        }
    }

    public void UpdateConnectionStatus(bool connected, string status)
    {
        IsConnected = connected;
        ConnectionStatus = status;
    }
}