using Microsoft.Extensions.Logging;
using ProTyres.Web.Services.Interfaces;
using ProTyres.Web.Models;
using System;
using System.Net;
using System.Net.Sockets;

namespace ProTyres.Web.Services
{
    public class ErrorHandlingService : IErrorHandlingService
    {
        private readonly ILogger<ErrorHandlingService> _logger;
        private readonly INotificationService _notificationService;

        public ErrorHandlingService(
            ILogger<ErrorHandlingService> logger,
            INotificationService notificationService)
        {
            _logger = logger;
            _notificationService = notificationService;
        }

        public async Task LogErrorAsync(Exception exception, string? context = null)
        {
            var errorId = Guid.NewGuid().ToString();
            var contextInfo = !string.IsNullOrEmpty(context) ? $" Context: {context}" : string.Empty;
            
            _logger.LogError(exception, "Error {ErrorId}: {Message}.{Context}", 
                errorId, exception.Message, contextInfo);
                
            await Task.CompletedTask;
        }

        public async Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> operation, 
            int maxRetries = 3, 
            TimeSpan? delay = null,
            string? context = null)
        {
            var retryDelay = delay ?? TimeSpan.FromSeconds(1);
            Exception? lastException = null;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (Exception ex) when (attempt < maxRetries && IsRetryableException(ex))
                {
                    lastException = ex;
                    await LogErrorAsync(ex, $"{context} - Attempt {attempt}/{maxRetries}");
                    
                    if (attempt < maxRetries)
                    {
                        await Task.Delay(retryDelay * attempt); // Exponential backoff
                    }
                }
            }

            // Final attempt or non-retryable exception
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                await LogErrorAsync(ex, $"{context} - Final attempt failed");
                throw;
            }
        }

        public async Task ExecuteWithRetryAsync(
            Func<Task> operation, 
            int maxRetries = 3, 
            TimeSpan? delay = null,
            string? context = null)
        {
            await ExecuteWithRetryAsync(async () =>
            {
                await operation();
                return true; // Return dummy value for generic method
            }, maxRetries, delay, context);
        }

        public void NotifyUser(string message, NotificationSeverity severity)
        {
            Task.Run(async () =>
            {
                switch (severity)
                {
                    case NotificationSeverity.Success:
                        await _notificationService.ShowSuccessAsync(message);
                        break;
                    case NotificationSeverity.Error:
                        await _notificationService.ShowErrorAsync(message);
                        break;
                    case NotificationSeverity.Warning:
                        await _notificationService.ShowWarningAsync(message);
                        break;
                    case NotificationSeverity.Info:
                    default:
                        await _notificationService.ShowInfoAsync(message);
                        break;
                }
            });
        }

        private static bool IsRetryableException(Exception exception)
        {
            return exception switch
            {
                HttpRequestException httpEx => IsRetryableHttpStatusCode(httpEx),
                TaskCanceledException => true, // Timeout
                SocketException => true,
                _ => false
            };
        }

        private static bool IsRetryableHttpStatusCode(HttpRequestException httpException)
        {
            // Check if the exception message contains specific HTTP status codes
            var message = httpException.Message.ToLower();
            
            return message.Contains("500") ||  // Internal Server Error
                   message.Contains("502") ||  // Bad Gateway
                   message.Contains("503") ||  // Service Unavailable
                   message.Contains("504") ||  // Gateway Timeout
                   message.Contains("408") ||  // Request Timeout
                   message.Contains("429");   // Too Many Requests
        }
    }
}
