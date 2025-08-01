using CommunityToolkit.Mvvm.ComponentModel;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class SubscriptionViewModel : ObservableObject
{
    private readonly IServiceBusService _serviceBusService;
    private readonly ILogService _logService;

    public SubscriptionViewModel(IServiceBusService serviceBusService, ILogService logService)
    {
        _serviceBusService = serviceBusService;
        _logService = logService;
    }
}