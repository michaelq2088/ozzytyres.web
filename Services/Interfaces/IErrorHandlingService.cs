using System;
using ProTyres.Web.Models;

namespace ProTyres.Web.Services.Interfaces
{
    public interface IErrorHandlingService
    {
        Task LogErrorAsync(Exception exception, string? context = null);
        Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> operation, 
            int maxRetries = 3, 
            TimeSpan? delay = null,
            string? context = null);
        Task ExecuteWithRetryAsync(
            Func<Task> operation, 
            int maxRetries = 3, 
            TimeSpan? delay = null,
            string? context = null);
        void NotifyUser(string message, NotificationSeverity severity);
    }
}
