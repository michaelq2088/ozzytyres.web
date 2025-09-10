using Microsoft.JSInterop;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

public class AppStateService : IAppStateService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<AppStateService> _logger;
    
    private bool _isDarkMode = false;
    private bool _isLoading = false;
    private string _preferredLanguage = "en";
    private string _currentPage = "/";
    private readonly Dictionary<string, object> _formData = new();

    public event Action? OnStateChanged;
    public event Action? StateChanged;

    public AppStateService(IJSRuntime jsRuntime, ILogger<AppStateService> logger)
    {
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    public bool IsDarkMode => _isDarkMode;
    public bool IsLoading => _isLoading;
    public string PreferredLanguage => _preferredLanguage;
    public string CurrentLanguage => _preferredLanguage;
    public string CurrentPage => _currentPage;
    public Dictionary<string, object> FormData => _formData;

    public async Task SetDarkModeAsync(bool isDark)
    {
        try
        {
            _isDarkMode = isDark;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "darkMode", isDark.ToString());
            
            var bodyClass = isDark ? "dark" : "";
            await _jsRuntime.InvokeVoidAsync("document.body.className = arguments[0]", bodyClass);
            
            NotifyStateChanged();
            _logger.LogInformation("Dark mode set to: {IsDark}", isDark);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting dark mode");
        }
    }

    public void SetLoading(bool loading)
    {
        _isLoading = loading;
        NotifyStateChanged();
    }

    public Task SetLoadingAsync(bool loading)
    {
        SetLoading(loading);
        return Task.CompletedTask;
    }

    public async Task SetLanguageAsync(string language)
    {
        try
        {
            _preferredLanguage = language;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "preferredLanguage", language);
            NotifyStateChanged();
            _logger.LogInformation("Language set to: {Language}", language);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting language");
        }
    }

    public void SetCurrentPage(string page)
    {
        _currentPage = page;
        NotifyStateChanged();
    }

    public Task SetCurrentPageAsync(string page)
    {
        SetCurrentPage(page);
        return Task.CompletedTask;
    }

    public void UpdateFormData(string key, object value)
    {
        _formData[key] = value;
        NotifyStateChanged();
    }

    public void ClearFormData()
    {
        _formData.Clear();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() 
    {
        OnStateChanged?.Invoke();
        StateChanged?.Invoke();
    }
}
