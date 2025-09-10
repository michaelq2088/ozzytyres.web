// Enhanced navigation functions for Blazor application
window.blazorNavigation = {
    // Open URL in new tab/window
    openInNewTab: function (url) {
        window.open(url, '_blank', 'noopener,noreferrer');
    },

    // Confirm navigation with user
    confirmNavigation: function (message) {
        return confirm(message || 'Are you sure you want to navigate away from this page?');
    },

    // Scroll to element after navigation
    scrollToElement: function (elementId, behavior = 'smooth') {
        const element = document.getElementById(elementId);
        if (element) {
            element.scrollIntoView({ behavior: behavior, block: 'start' });
            return true;
        }
        return false;
    },

    // Get current scroll position
    getScrollPosition: function () {
        return {
            x: window.pageXOffset || document.documentElement.scrollLeft,
            y: window.pageYOffset || document.documentElement.scrollTop
        };
    },

    // Restore scroll position
    setScrollPosition: function (x, y) {
        window.scrollTo(x, y);
    },

    // Check if browser supports history API
    supportsHistoryAPI: function () {
        return !!(window.history && window.history.pushState);
    },

    // Add state to browser history
    pushState: function (state, title, url) {
        if (this.supportsHistoryAPI()) {
            window.history.pushState(state, title, url);
        }
    },

    // Replace current state in browser history
    replaceState: function (state, title, url) {
        if (this.supportsHistoryAPI()) {
            window.history.replaceState(state, title, url);
        }
    },

    // Navigate back in history
    goBack: function () {
        window.history.back();
    },

    // Navigate forward in history
    goForward: function () {
        window.history.forward();
    },

    // Get current URL parts
    getUrlParts: function () {
        const url = new URL(window.location.href);
        return {
            protocol: url.protocol,
            hostname: url.hostname,
            port: url.port,
            pathname: url.pathname,
            search: url.search,
            hash: url.hash,
            origin: url.origin
        };
    },

    // Parse query string into object
    parseQueryString: function (queryString) {
        const params = new URLSearchParams(queryString || window.location.search);
        const result = {};
        for (const [key, value] of params) {
            result[key] = value;
        }
        return result;
    },

    // Build query string from object
    buildQueryString: function (params) {
        const searchParams = new URLSearchParams();
        for (const [key, value] of Object.entries(params)) {
            if (value !== null && value !== undefined) {
                searchParams.append(key, value.toString());
            }
        }
        return searchParams.toString();
    },

    // Check if current page is being viewed in iframe
    isInIframe: function () {
        try {
            return window.self !== window.top;
        } catch (e) {
            return true;
        }
    },

    // Get referrer information
    getReferrer: function () {
        return document.referrer;
    },

    // Set page title
    setTitle: function (title) {
        document.title = title;
    },

    // Add event listener for browser back/forward navigation
    onPopState: function (dotNetObjectReference) {
        window.addEventListener('popstate', function (event) {
            dotNetObjectReference.invokeMethodAsync('OnPopState', event.state);
        });
    },

    // Remove popstate event listener
    removePopStateListener: function () {
        // Note: This is a simplified version. In a real implementation,
        // you'd want to store and remove specific listeners
        window.removeEventListener('popstate', arguments.callee);
    },

    // Check if URL is external
    isExternalUrl: function (url) {
        try {
            const urlObj = new URL(url, window.location.origin);
            return urlObj.origin !== window.location.origin;
        } catch (e) {
            return false;
        }
    },

    // Preload page for faster navigation
    preloadPage: function (url) {
        const link = document.createElement('link');
        link.rel = 'prefetch';
        link.href = url;
        document.head.appendChild(link);
    },

    // Copy current URL to clipboard
    copyCurrentUrl: function () {
        if (navigator.clipboard && navigator.clipboard.writeText) {
            return navigator.clipboard.writeText(window.location.href)
                .then(() => true)
                .catch(() => false);
        }
        
        // Fallback for older browsers
        try {
            const textArea = document.createElement('textarea');
            textArea.value = window.location.href;
            document.body.appendChild(textArea);
            textArea.select();
            const successful = document.execCommand('copy');
            document.body.removeChild(textArea);
            return Promise.resolve(successful);
        } catch (e) {
            return Promise.resolve(false);
        }
    }
};

// Initialize navigation tracking
(function () {
    // Track page views for analytics (placeholder)
    const trackPageView = function () {
        console.log('Page view tracked:', window.location.pathname);
        // In a real application, you would send this to your analytics service
    };

    // Track initial page load
    trackPageView();

    // Track navigation events
    let currentPath = window.location.pathname;
    const observer = new MutationObserver(function (mutations) {
        if (window.location.pathname !== currentPath) {
            currentPath = window.location.pathname;
            trackPageView();
        }
    });

    // Start observing
    observer.observe(document, { childList: true, subtree: true });
})();
