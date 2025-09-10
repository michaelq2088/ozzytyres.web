namespace ProTyres.Web.Services.Interfaces;

public interface IAppStateService
{
    event Action? OnStateChanged;
    event Action? StateChanged;
    
    // Theme management
    bool IsDarkMode { get; }
    Task SetDarkModeAsync(bool isDark);
    
    // Loading states
    bool IsLoading { get; }
    void SetLoading(bool loading);
    Task SetLoadingAsync(bool loading);
    
    // User preferences
    string PreferredLanguage { get; }
    string CurrentLanguage { get; }
    Task SetLanguageAsync(string language);
    
    // Navigation state
    string CurrentPage { get; }
    void SetCurrentPage(string page);
    Task SetCurrentPageAsync(string page);
    
    // Form state
    Dictionary<string, object> FormData { get; }
    void UpdateFormData(string key, object value);
    void ClearFormData();
}
