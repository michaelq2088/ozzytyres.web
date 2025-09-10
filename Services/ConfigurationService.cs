using Microsoft.Extensions.Configuration;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ConfigurationService> _logger;

    public ConfigurationService(IConfiguration configuration, ILogger<ConfigurationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public string ApiBaseUrl => GetValue("ApiSettings:BaseUrl", "https://localhost:7001/api/");
    public string CompanyName => GetValue("Company:Name", "ProTyres");
    public string ContactEmail => GetValue("Company:Email", "info@protyres.co.uk");
    public string ContactPhone => GetValue("Company:Phone", "+44 161 123 4567");
    public string BusinessAddress => GetValue("Company:Address", "123 Auto Service Lane, Manchester, M1 2AB");
    public string GoogleMapsApiKey => GetValue("GoogleMaps:ApiKey", string.Empty);
    public TimeSpan DefaultCacheExpiry => TimeSpan.FromMinutes(GetValue("Cache:DefaultExpiryMinutes", 30));
    public bool EnableDetailedLogging => GetValue("Logging:EnableDetailed", false);

    public T GetValue<T>(string key, T defaultValue = default!)
    {
        try
        {
            var value = _configuration[key];
            
            if (value == null)
            {
                _logger.LogDebug("Configuration key '{Key}' not found, using default value", key);
                return defaultValue;
            }

            if (typeof(T) == typeof(string))
            {
                return (T)(object)value;
            }

            if (typeof(T) == typeof(bool))
            {
                return (T)(object)bool.Parse(value);
            }

            if (typeof(T) == typeof(int))
            {
                return (T)(object)int.Parse(value);
            }

            if (typeof(T) == typeof(TimeSpan))
            {
                return (T)(object)TimeSpan.Parse(value);
            }

            // For complex types, use JSON deserialization
            return System.Text.Json.JsonSerializer.Deserialize<T>(value) ?? defaultValue;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading configuration key '{Key}', using default value", key);
            return defaultValue;
        }
    }

    public async Task<T> GetValueAsync<T>(string key, T defaultValue = default!)
    {
        return await Task.FromResult(GetValue(key, defaultValue));
    }

    public async Task SetValueAsync<T>(string key, T value)
    {
        // Note: This is a simplified implementation for demonstration purposes
        // In a real application, you would typically persist this to a database or configuration store
        // For now, we'll just log the operation
        _logger.LogInformation("Configuration value set: {Key} = {Value}", key, value);
        await Task.CompletedTask;
    }
}
