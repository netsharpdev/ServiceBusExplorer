using ServiceBusExplorer.Maui.ViewModels;

namespace ServiceBusExplorer.Maui.Views;

public partial class TopicPage : ContentPage
{
    public TopicPage(TopicViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}