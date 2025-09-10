using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ProTyres.Web.Services.Interfaces;
using System.Web;

namespace ProTyres.Web.Services
{
    /// <summary>
    /// Enhanced navigation service providing advanced routing and navigation capabilities
    /// </summary>
    public class NavigationService : INavigationService, IDisposable
    {
        private readonly NavigationManager _navigationManager;
        private readonly IJSRuntime _jsRuntime;
        private readonly ILogger<NavigationService> _logger;
        private bool _disposed = false;

        public NavigationService(
            NavigationManager navigationManager, 
            IJSRuntime jsRuntime,
            ILogger<NavigationService> logger)
        {
            _navigationManager = navigationManager;
            _jsRuntime = jsRuntime;
            _logger = logger;
            
            // Subscribe to location changes
            _navigationManager.LocationChanged += OnLocationChanged;
        }

        public event EventHandler<string>? LocationChanged;

        public void NavigateTo(string uri, bool forceLoad = false)
        {
            try
            {
                _logger.LogInformation("Navigating to: {Uri}", uri);
                _navigationManager.NavigateTo(uri, forceLoad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error navigating to {Uri}", uri);
                throw;
            }
        }

        public void NavigateToWithParameters(string route, Dictionary<string, object> parameters)
        {
            try
            {
                var uri = route;
                if (parameters.Count > 0)
                {
                    var paramString = string.Join("/", parameters.Select(p => p.Value?.ToString()));
                    uri = $"{route.TrimEnd('/')}/{paramString}";
                }
                
                NavigateTo(uri);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error navigating to {Route} with parameters", route);
                throw;
            }
        }

        public void NavigateToWithQuery(string route, Dictionary<string, string> queryParams)
        {
            try
            {
                var uri = route;
                if (queryParams.Count > 0)
                {
                    var queryString = string.Join("&", 
                        queryParams.Select(kvp => $"{HttpUtility.UrlEncode(kvp.Key)}={HttpUtility.UrlEncode(kvp.Value)}"));
                    uri = $"{route}?{queryString}";
                }
                
                NavigateTo(uri);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error navigating to {Route} with query parameters", route);
                throw;
            }
        }

        public async Task NavigateBackAsync()
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("history.back");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error navigating back");
                // Fallback to home page if history.back fails
                NavigateTo("/");
            }
        }

        public string GetCurrentUri()
        {
            return _navigationManager.Uri;
        }

        public string GetCurrentRoute()
        {
            var uri = new Uri(_navigationManager.Uri);
            return uri.AbsolutePath;
        }

        public Dictionary<string, string> GetQueryParameters()
        {
            var uri = new Uri(_navigationManager.Uri);
            var queryParams = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(uri.Query))
            {
                var query = HttpUtility.ParseQueryString(uri.Query);
                foreach (string? key in query.AllKeys)
                {
                    if (key != null)
                    {
                        queryParams[key] = query[key] ?? string.Empty;
                    }
                }
            }
            
            return queryParams;
        }

        public bool IsCurrentRoute(string pattern)
        {
            var currentRoute = GetCurrentRoute().ToLowerInvariant();
            var normalizedPattern = pattern.ToLowerInvariant();
            
            // Handle exact match
            if (currentRoute == normalizedPattern)
                return true;
            
            // Handle wildcard patterns
            if (normalizedPattern.EndsWith("*"))
            {
                var basePattern = normalizedPattern.TrimEnd('*');
                return currentRoute.StartsWith(basePattern);
            }
            
            return false;
        }

        public List<BreadcrumbItem> GetBreadcrumbs()
        {
            var breadcrumbs = new List<BreadcrumbItem>();
            var currentRoute = GetCurrentRoute();
            
            // Always add home
            breadcrumbs.Add(new BreadcrumbItem 
            { 
                Title = "Home", 
                Url = "/", 
                IsActive = currentRoute == "/" 
            });
            
            // Parse route segments
            var segments = currentRoute.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var currentPath = "";
            
            for (int i = 0; i < segments.Length; i++)
            {
                currentPath += "/" + segments[i];
                var isLast = i == segments.Length - 1;
                
                breadcrumbs.Add(new BreadcrumbItem
                {
                    Title = FormatBreadcrumbTitle(segments[i]),
                    Url = currentPath,
                    IsActive = isLast
                });
            }
            
            return breadcrumbs;
        }

        private void OnLocationChanged(object? sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
        {
            LocationChanged?.Invoke(this, e.Location);
        }

        private static string FormatBreadcrumbTitle(string segment)
        {
            // Convert kebab-case or camelCase to Title Case
            var words = segment.Split('-', '_');
            return string.Join(" ", words.Select(word => 
                char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _navigationManager.LocationChanged -= OnLocationChanged;
                _disposed = true;
            }
        }
    }
}
