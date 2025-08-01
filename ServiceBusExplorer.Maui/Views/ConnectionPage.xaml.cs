using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class ConnectionPage : ContentPage
{
    public ConnectionPage(ConnectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}