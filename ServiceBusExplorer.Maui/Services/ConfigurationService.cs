namespace ServiceBusExplorer.Maui.Services;

public class ConfigurationService : IConfigurationService
{
    private const string ConnectionStringsKey = "ConnectionStrings";

    public Task<string?> GetSettingAsync(string key)
    {
        var value = Preferences.Get(key, null);
        return Task.FromResult(value);
    }

    public Task SetSettingAsync(string key, string value)
    {
        Preferences.Set(key, value);
        return Task.CompletedTask;
    }

    public Task RemoveSettingAsync(string key)
    {
        Preferences.Remove(key);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<string>> GetConnectionStringsAsync()
    {
        var connectionStringsJson = await GetSettingAsync(ConnectionStringsKey);
        if (string.IsNullOrEmpty(connectionStringsJson))
            return Enumerable.Empty<string>();

        try
        {
            var connectionStrings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(connectionStringsJson);
            return connectionStrings?.Keys ?? Enumerable.Empty<string>();
        }
        catch
        {
            return Enumerable.Empty<string>();
        }
    }

    public async Task SaveConnectionStringAsync(string name, string connectionString)
    {
        var connectionStringsJson = await GetSettingAsync(ConnectionStringsKey);
        var connectionStrings = new Dictionary<string, string>();

        if (!string.IsNullOrEmpty(connectionStringsJson))
        {
            try
            {
                connectionStrings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(connectionStringsJson) ?? new();
            }
            catch
            {
                // If deserialization fails, start with empty dictionary
            }
        }

        connectionStrings[name] = connectionString;
        var updatedJson = System.Text.Json.JsonSerializer.Serialize(connectionStrings);
        await SetSettingAsync(ConnectionStringsKey, updatedJson);
    }

    public async Task RemoveConnectionStringAsync(string name)
    {
        var connectionStringsJson = await GetSettingAsync(ConnectionStringsKey);
        if (string.IsNullOrEmpty(connectionStringsJson))
            return;

        try
        {
            var connectionStrings = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(connectionStringsJson);
            if (connectionStrings?.Remove(name) == true)
            {
                var updatedJson = System.Text.Json.JsonSerializer.Serialize(connectionStrings);
                await SetSettingAsync(ConnectionStringsKey, updatedJson);
            }
        }
        catch
        {
            // If deserialization fails, ignore
        }
    }
}