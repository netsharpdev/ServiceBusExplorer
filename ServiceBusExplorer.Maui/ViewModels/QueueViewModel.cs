using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiceBusExplorer.Maui.Services;
using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class QueueViewModel : ObservableObject
{
    private readonly IServiceBusService _serviceBusService;
    private readonly ILogService _logService;

    public QueueViewModel(IServiceBusService serviceBusService, ILogService logService)
    {
        _serviceBusService = serviceBusService;
        _logService = logService;
        Queues = new ObservableCollection<QueueInfo>();
    }

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private QueueInfo? selectedQueue;

    public ObservableCollection<QueueInfo> Queues { get; }

    [RelayCommand]
    private async Task LoadQueuesAsync()
    {
        if (!_serviceBusService.IsConnected)
        {
            await Shell.Current.DisplayAlert("Not Connected", "Please connect to a Service Bus namespace first.", "OK");
            return;
        }

        IsLoading = true;
        try
        {
            var queues = await _serviceBusService.GetQueuesAsync();
            Queues.Clear();
            foreach (var queue in queues)
            {
                Queues.Add(queue);
            }
            await _logService.LogInfoAsync($"Loaded {queues.Count} queues.");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error loading queues: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", $"Error loading queues: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadQueuesAsync();
    }

    [RelayCommand]
    private async Task CreateQueueAsync()
    {
        // TODO: Implement queue creation dialog
        await Shell.Current.DisplayAlert("Not Implemented", "Queue creation will be implemented in a future version.", "OK");
    }

    [RelayCommand]
    private async Task DeleteQueueAsync(QueueInfo queue)
    {
        if (queue == null) return;

        var result = await Shell.Current.DisplayAlert("Confirm Delete", $"Are you sure you want to delete the queue '{queue.Name}'?", "Yes", "No");
        if (!result) return;

        try
        {
            await _serviceBusService.DeleteQueueAsync(queue.Name);
            await LoadQueuesAsync();
            await _logService.LogInfoAsync($"Deleted queue '{queue.Name}'.");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error deleting queue: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", $"Error deleting queue: {ex.Message}", "OK");
        }
    }
}