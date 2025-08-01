using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class QueuePage : ContentPage
{
    public QueuePage(QueueViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}