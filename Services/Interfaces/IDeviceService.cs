namespace ProTyres.Web.Services.Interfaces;

/// <summary>
/// Service for detecting device capabilities and screen size
/// </summary>
public interface IDeviceService
{
    /// <summary>
    /// Gets whether the current device is mobile
    /// </summary>
    Task<bool> IsMobileAsync();
    
    /// <summary>
    /// Gets whether the current device is tablet
    /// </summary>
    Task<bool> IsTabletAsync();
    
    /// <summary>
    /// Gets whether the current device is desktop
    /// </summary>
    Task<bool> IsDesktopAsync();
    
    /// <summary>
    /// Gets the current screen width
    /// </summary>
    Task<int> GetScreenWidthAsync();
    
    /// <summary>
    /// Gets the current screen height
    /// </summary>
    Task<int> GetScreenHeightAsync();
    
    /// <summary>
    /// Event that fires when screen size changes
    /// </summary>
    event Func<Task>? ScreenSizeChanged;
}
