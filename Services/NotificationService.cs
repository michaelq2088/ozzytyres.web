using Microsoft.JSInterop;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

/// <summary>
/// Implementation of notification service using browser notifications
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IJSRuntime jsRuntime, ILogger<NotificationService> logger)
    {
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    public async Task ShowSuccessAsync(string message, string? title = null)
    {
        await ShowNotificationAsync("success", message, title ?? "Success");
    }

    public async Task ShowErrorAsync(string message, string? title = null)
    {
        await ShowNotificationAsync("error", message, title ?? "Error");
    }

    public async Task ShowInfoAsync(string message, string? title = null)
    {
        await ShowNotificationAsync("info", message, title ?? "Information");
    }

    public async Task ShowWarningAsync(string message, string? title = null)
    {
        await ShowNotificationAsync("warning", message, title ?? "Warning");
    }

    private async Task ShowNotificationAsync(string type, string message, string title)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("showNotification", type, title, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to show {Type} notification: {Message}", type, message);
            // Fallback to console log if JS interop fails
            await _jsRuntime.InvokeVoidAsync("console.log", $"[{type.ToUpper()}] {title}: {message}");
        }
    }
}
