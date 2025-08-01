using CommunityToolkit.Mvvm.ComponentModel;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class TopicViewModel : ObservableObject
{
    private readonly IServiceBusService _serviceBusService;
    private readonly ILogService _logService;

    public TopicViewModel(IServiceBusService serviceBusService, ILogService logService)
    {
        _serviceBusService = serviceBusService;
        _logService = logService;
    }
}