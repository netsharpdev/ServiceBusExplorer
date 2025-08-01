using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class EventHubPage : ContentPage
{
    public EventHubPage(EventHubViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}