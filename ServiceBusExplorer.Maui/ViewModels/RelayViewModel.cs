using CommunityToolkit.Mvvm.ComponentModel;
using ServiceBusExplorer.Maui.Services;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class RelayViewModel : ObservableObject
{
    private readonly IRelayService _relayService;
    private readonly ILogService _logService;

    public RelayViewModel(IRelayService relayService, ILogService logService)
    {
        _relayService = relayService;
        _logService = logService;
    }
}