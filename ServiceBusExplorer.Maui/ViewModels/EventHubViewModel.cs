using CommunityToolkit.Mvvm.ComponentModel;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class EventHubViewModel : ObservableObject
{
    private readonly IEventHubService _eventHubService;
    private readonly ILogService _logService;

    public EventHubViewModel(IEventHubService eventHubService, ILogService logService)
    {
        _eventHubService = eventHubService;
        _logService = logService;
    }
}