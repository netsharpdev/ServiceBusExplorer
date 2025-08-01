using ServiceBusExplorer.Maui.Views;

namespace ServiceBusExplorer.Maui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}