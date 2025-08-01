using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class NotificationHubPage : ContentPage
{
    public NotificationHubPage(NotificationHubViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}