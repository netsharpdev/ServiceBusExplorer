namespace ServiceBusExplorer.Maui.Services;

public interface IConfigurationService
{
    Task<string?> GetSettingAsync(string key);
    Task SetSettingAsync(string key, string value);
    Task RemoveSettingAsync(string key);
    Task<IEnumerable<string>> GetConnectionStringsAsync();
    Task SaveConnectionStringAsync(string name, string connectionString);
    Task RemoveConnectionStringAsync(string name);
}