using Microsoft.AspNetCore.Components;

namespace ProTyres.Web.Services.Interfaces
{
    /// <summary>
    /// Service for handling navigation operations with enhanced functionality
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Navigate to a specific route
        /// </summary>
        /// <param name="uri">The URI to navigate to</param>
        /// <param name="forceLoad">Whether to force a page reload</param>
        void NavigateTo(string uri, bool forceLoad = false);

        /// <summary>
        /// Navigate to a route with parameters
        /// </summary>
        /// <param name="route">The base route</param>
        /// <param name="parameters">Route parameters</param>
        void NavigateToWithParameters(string route, Dictionary<string, object> parameters);

        /// <summary>
        /// Navigate to a route with query parameters
        /// </summary>
        /// <param name="route">The base route</param>
        /// <param name="queryParams">Query parameters</param>
        void NavigateToWithQuery(string route, Dictionary<string, string> queryParams);

        /// <summary>
        /// Navigate back in browser history
        /// </summary>
        Task NavigateBackAsync();

        /// <summary>
        /// Get the current URI
        /// </summary>
        string GetCurrentUri();

        /// <summary>
        /// Get the current route without query parameters
        /// </summary>
        string GetCurrentRoute();

        /// <summary>
        /// Get query parameters from current URI
        /// </summary>
        Dictionary<string, string> GetQueryParameters();

        /// <summary>
        /// Check if the current route matches a pattern
        /// </summary>
        /// <param name="pattern">The route pattern to match</param>
        bool IsCurrentRoute(string pattern);

        /// <summary>
        /// Event fired when navigation occurs
        /// </summary>
        event EventHandler<string> LocationChanged;

        /// <summary>
        /// Generate breadcrumb navigation items for current route
        /// </summary>
        List<BreadcrumbItem> GetBreadcrumbs();
    }

    /// <summary>
    /// Represents a breadcrumb navigation item
    /// </summary>
    public class BreadcrumbItem
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
