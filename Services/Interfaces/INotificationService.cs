using ProTyres.Web.Models.DTOs;

namespace ProTyres.Web.Services.Interfaces;

/// <summary>
/// Service for displaying notifications to users
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Shows a success notification
    /// </summary>
    Task ShowSuccessAsync(string message, string? title = null);
    
    /// <summary>
    /// Shows an error notification
    /// </summary>
    Task ShowErrorAsync(string message, string? title = null);
    
    /// <summary>
    /// Shows an information notification
    /// </summary>
    Task ShowInfoAsync(string message, string? title = null);
    
    /// <summary>
    /// Shows a warning notification
    /// </summary>
    Task ShowWarningAsync(string message, string? title = null);
}
