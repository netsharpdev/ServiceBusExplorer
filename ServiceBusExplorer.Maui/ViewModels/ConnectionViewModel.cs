using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServiceBusExplorer.Maui.Services;
using System.Collections.ObjectModel;

namespace ServiceBusExplorer.Maui.ViewModels;

public partial class ConnectionViewModel : ObservableObject
{
    private readonly IServiceBusService _serviceBusService;
    private readonly IConfigurationService _configurationService;
    private readonly ILogService _logService;

    public ConnectionViewModel(IServiceBusService serviceBusService, IConfigurationService configurationService, ILogService logService)
    {
        _serviceBusService = serviceBusService;
        _configurationService = configurationService;
        _logService = logService;
        SavedConnectionStrings = new ObservableCollection<string>();
        LoadSavedConnectionStringsAsync();
    }

    [ObservableProperty]
    private string connectionString = string.Empty;

    [ObservableProperty]
    private string connectionName = string.Empty;

    [ObservableProperty]
    private bool isConnecting;

    [ObservableProperty]
    private bool isConnected;

    [ObservableProperty]
    private string connectionStatus = "Not Connected";

    public ObservableCollection<string> SavedConnectionStrings { get; }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter a connection string.", "OK");
            return;
        }

        IsConnecting = true;
        try
        {
            var success = await _serviceBusService.ConnectAsync(ConnectionString);
            if (success)
            {
                IsConnected = true;
                ConnectionStatus = "Connected";
                await _logService.LogInfoAsync($"Successfully connected to Service Bus namespace.");
                await Shell.Current.DisplayAlert("Success", "Successfully connected to Service Bus namespace.", "OK");
            }
            else
            {
                IsConnected = false;
                ConnectionStatus = "Connection Failed";
                await _logService.LogErrorAsync("Failed to connect to Service Bus namespace.");
                await Shell.Current.DisplayAlert("Error", "Failed to connect to Service Bus namespace. Please check your connection string.", "OK");
            }
        }
        catch (Exception ex)
        {
            IsConnected = false;
            ConnectionStatus = "Connection Failed";
            await _logService.LogErrorAsync($"Error connecting to Service Bus: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", $"Error connecting to Service Bus: {ex.Message}", "OK");
        }
        finally
        {
            IsConnecting = false;
        }
    }

    [RelayCommand]
    private async Task DisconnectAsync()
    {
        try
        {
            await _serviceBusService.DisconnectAsync();
            IsConnected = false;
            ConnectionStatus = "Disconnected";
            await _logService.LogInfoAsync("Disconnected from Service Bus namespace.");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error disconnecting from Service Bus: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SaveConnectionStringAsync()
    {
        if (string.IsNullOrWhiteSpace(ConnectionName) || string.IsNullOrWhiteSpace(ConnectionString))
        {
            await Shell.Current.DisplayAlert("Error", "Please enter both connection name and connection string.", "OK");
            return;
        }

        try
        {
            await _configurationService.SaveConnectionStringAsync(ConnectionName, ConnectionString);
            await LoadSavedConnectionStringsAsync();
            await _logService.LogInfoAsync($"Saved connection string '{ConnectionName}'.");
            await Shell.Current.DisplayAlert("Success", "Connection string saved successfully.", "OK");
            ConnectionName = string.Empty;
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error saving connection string: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", $"Error saving connection string: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task LoadConnectionStringAsync(string connectionName)
    {
        if (string.IsNullOrWhiteSpace(connectionName))
            return;

        try
        {
            var connectionStringsJson = await _configurationService.GetSettingAsync("ConnectionStrings");
            if (!string.IsNullOrEmpty(connectionStringsJson))
            {
                var connectionStrings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(connectionStringsJson);
                if (connectionStrings?.TryGetValue(connectionName, out var connStr) == true)
                {
                    ConnectionString = connStr;
                }
            }
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error loading connection string: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteConnectionStringAsync(string connectionName)
    {
        if (string.IsNullOrWhiteSpace(connectionName))
            return;

        var result = await Shell.Current.DisplayAlert("Confirm Delete", $"Are you sure you want to delete the connection '{connectionName}'?", "Yes", "No");
        if (!result)
            return;

        try
        {
            await _configurationService.RemoveConnectionStringAsync(connectionName);
            await LoadSavedConnectionStringsAsync();
            await _logService.LogInfoAsync($"Deleted connection string '{connectionName}'.");
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error deleting connection string: {ex.Message}");
            await Shell.Current.DisplayAlert("Error", $"Error deleting connection string: {ex.Message}", "OK");
        }
    }

    private async Task LoadSavedConnectionStringsAsync()
    {
        try
        {
            var connectionNames = await _configurationService.GetConnectionStringsAsync();
            SavedConnectionStrings.Clear();
            foreach (var name in connectionNames)
            {
                SavedConnectionStrings.Add(name);
            }
        }
        catch (Exception ex)
        {
            await _logService.LogErrorAsync($"Error loading saved connection strings: {ex.Message}");
        }
    }
}