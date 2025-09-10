namespace ProTyres.Web.Services.Interfaces;

public interface IConfigurationService
{
    string ApiBaseUrl { get; }
    string CompanyName { get; }
    string ContactEmail { get; }
    string ContactPhone { get; }
    string BusinessAddress { get; }
    string GoogleMapsApiKey { get; }
    TimeSpan DefaultCacheExpiry { get; }
    bool EnableDetailedLogging { get; }
    
    T GetValue<T>(string key, T defaultValue = default!);
    Task<T> GetValueAsync<T>(string key, T defaultValue = default!);
    Task SetValueAsync<T>(string key, T value);
}
