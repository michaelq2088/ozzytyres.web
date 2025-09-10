using Microsoft.AspNetCore.Components;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Extensions
{
    /// <summary>
    /// Extension methods for enhanced navigation functionality
    /// </summary>
    public static class NavigationExtensions
    {
        /// <summary>
        /// Navigate to a route with typed parameters
        /// </summary>
        public static void NavigateTo<T>(this INavigationService navigationService, string route, T parameters) where T : class
        {
            var properties = typeof(T).GetProperties();
            var paramDict = new Dictionary<string, object>();
            
            foreach (var property in properties)
            {
                var value = property.GetValue(parameters);
                if (value != null)
                {
                    paramDict[property.Name.ToLowerInvariant()] = value;
                }
            }
            
            navigationService.NavigateToWithParameters(route, paramDict);
        }

        /// <summary>
        /// Check if current route matches any of the provided patterns
        /// </summary>
        public static bool IsCurrentRoute(this INavigationService navigationService, params string[] patterns)
        {
            return patterns.Any(pattern => navigationService.IsCurrentRoute(pattern));
        }

        /// <summary>
        /// Get route parameter value by name
        /// </summary>
        public static T? GetRouteParameter<T>(this NavigationManager navigationManager, string parameterName)
        {
            var uri = new Uri(navigationManager.Uri);
            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            
            // This is a simplified implementation - in a real scenario you'd want to match against route templates
            // For now, we'll try to parse the last segment if it matches the parameter name pattern
            if (segments.Length > 0 && typeof(T) == typeof(int))
            {
                if (int.TryParse(segments.Last(), out var intValue))
                {
                    return (T)(object)intValue;
                }
            }
            
            return default(T);
        }

        /// <summary>
        /// Build URL with parameters
        /// </summary>
        public static string BuildUrl(string baseRoute, Dictionary<string, object>? parameters = null, Dictionary<string, string>? queryParams = null)
        {
            var url = baseRoute.TrimEnd('/');
            
            // Add route parameters
            if (parameters != null && parameters.Count > 0)
            {
                url += "/" + string.Join("/", parameters.Select(p => p.Value?.ToString()));
            }
            
            // Add query parameters
            if (queryParams != null && queryParams.Count > 0)
            {
                var queryString = string.Join("&", queryParams.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
                url += "?" + queryString;
            }
            
            return url;
        }

        /// <summary>
        /// Navigate with confirmation dialog
        /// </summary>
        public static Task NavigateWithConfirmationAsync(this INavigationService navigationService, string uri, string message = "Are you sure you want to navigate away from this page?")
        {
            // In a real implementation, you would show a confirmation dialog
            // For now, we'll just navigate directly
            // TODO: Implement IJSRuntime confirmation dialog when UI components are ready
            navigationService.NavigateTo(uri);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Navigate to external URL
        /// </summary>
        public static void NavigateToExternal(this NavigationManager navigationManager, string url, bool openInNewTab = false)
        {
            if (openInNewTab)
            {
                // This would require JavaScript interop to open in new tab
                // For now, we'll navigate in the same tab
                navigationManager.NavigateTo(url, forceLoad: true);
            }
            else
            {
                navigationManager.NavigateTo(url, forceLoad: true);
            }
        }
    }
}
