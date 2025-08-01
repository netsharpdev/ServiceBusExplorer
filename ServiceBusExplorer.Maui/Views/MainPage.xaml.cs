using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}