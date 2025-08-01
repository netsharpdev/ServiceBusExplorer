using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class RelayPage : ContentPage
{
    public RelayPage(RelayViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}