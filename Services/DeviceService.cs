using Microsoft.JSInterop;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

/// <summary>
/// Implementation of device detection service using JavaScript interop
/// </summary>
public class DeviceService : IDeviceService, IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<DeviceService> _logger;
    private IJSObjectReference? _jsModule;
    private DotNetObjectReference<DeviceService>? _objRef;

    public event Func<Task>? ScreenSizeChanged;

    public DeviceService(IJSRuntime jsRuntime, ILogger<DeviceService> logger)
    {
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    private async Task EnsureInitializedAsync()
    {
        if (_jsModule == null)
        {
            _jsModule = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/device-service.js");
            _objRef = DotNetObjectReference.Create(this);
            await _jsModule.InvokeVoidAsync("initialize", _objRef);
        }
    }

    public async Task<bool> IsMobileAsync()
    {
        await EnsureInitializedAsync();
        try
        {
            return await _jsModule!.InvokeAsync<bool>("isMobile");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to detect mobile device");
            return false;
        }
    }

    public async Task<bool> IsTabletAsync()
    {
        await EnsureInitializedAsync();
        try
        {
            return await _jsModule!.InvokeAsync<bool>("isTablet");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to detect tablet device");
            return false;
        }
    }

    public async Task<bool> IsDesktopAsync()
    {
        await EnsureInitializedAsync();
        try
        {
            return await _jsModule!.InvokeAsync<bool>("isDesktop");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to detect desktop device");
            return true; // Default to desktop
        }
    }

    public async Task<int> GetScreenWidthAsync()
    {
        await EnsureInitializedAsync();
        try
        {
            return await _jsModule!.InvokeAsync<int>("getScreenWidth");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get screen width");
            return 1920; // Default width
        }
    }

    public async Task<int> GetScreenHeightAsync()
    {
        await EnsureInitializedAsync();
        try
        {
            return await _jsModule!.InvokeAsync<int>("getScreenHeight");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get screen height");
            return 1080; // Default height
        }
    }

    [JSInvokable]
    public async Task OnScreenSizeChanged()
    {
        if (ScreenSizeChanged != null)
        {
            await ScreenSizeChanged.Invoke();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_jsModule != null)
        {
            await _jsModule.DisposeAsync();
        }
        _objRef?.Dispose();
    }
}
