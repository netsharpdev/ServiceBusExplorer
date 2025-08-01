using Microsoft.Extensions.Logging;
using ServiceBusExplorer.Maui.ViewModels;
using ServiceBusExplorer.Maui.Views;
using ServiceBusExplorer.Maui.Services;
using CommunityToolkit.Maui;

namespace ServiceBusExplorer.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddLogging(configure => configure.AddDebug());
#endif

        // Register ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<ConnectionViewModel>();
        builder.Services.AddTransient<QueueViewModel>();
        builder.Services.AddTransient<TopicViewModel>();
        builder.Services.AddTransient<SubscriptionViewModel>();
        builder.Services.AddTransient<EventHubViewModel>();
        builder.Services.AddTransient<NotificationHubViewModel>();
        builder.Services.AddTransient<RelayViewModel>();

        // Register Views
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ConnectionPage>();
        builder.Services.AddTransient<QueuePage>();
        builder.Services.AddTransient<TopicPage>();
        builder.Services.AddTransient<SubscriptionPage>();
        builder.Services.AddTransient<EventHubPage>();
        builder.Services.AddTransient<NotificationHubPage>();
        builder.Services.AddTransient<RelayPage>();

        // Register Services
        builder.Services.AddSingleton<IServiceBusService, ServiceBusService>();
        builder.Services.AddSingleton<IEventHubService, EventHubService>();
        builder.Services.AddSingleton<INotificationHubService, NotificationHubService>();
        builder.Services.AddSingleton<IRelayService, RelayService>();
        builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
        builder.Services.AddSingleton<ILogService, LogService>();

        return builder.Build();
    }
}