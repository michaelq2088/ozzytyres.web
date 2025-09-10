using Microsoft.AspNetCore.Components;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services
{
    /// <summary>
    /// Service for managing and optimizing image assets
    /// </summary>
    public class ImageService : IImageService
    {
        private readonly NavigationManager _navigationManager;
        private readonly ILogger<ImageService> _logger;
        private readonly Dictionary<string, ImageMetadata> _imageMetadataCache = new();

        public ImageService(NavigationManager navigationManager, ILogger<ImageService> logger)
        {
            _navigationManager = navigationManager;
            _logger = logger;
            InitializeImageMetadata();
        }

        public string GetImageUrl(string imagePath, int? width = null, int? height = null, int quality = 85)
        {
            try
            {
                var baseUrl = _navigationManager.BaseUri.TrimEnd('/');
                var cleanPath = imagePath.TrimStart('/');
                
                // For now, return the direct path. In a production environment,
                // you would integrate with an image processing service
                var imageUrl = $"{baseUrl}/images/{cleanPath}";
                
                // Add query parameters for future image processing integration
                var queryParams = new List<string>();
                if (width.HasValue) queryParams.Add($"w={width}");
                if (height.HasValue) queryParams.Add($"h={height}");
                if (quality != 85) queryParams.Add($"q={quality}");
                
                if (queryParams.Count > 0)
                {
                    imageUrl += "?" + string.Join("&", queryParams);
                }
                
                return imageUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating image URL for {ImagePath}", imagePath);
                return GetFallbackImageUrl();
            }
        }

        public string GetResponsiveImageSrcSet(string imagePath)
        {
            try
            {
                var baseUrl = GetImageUrl(imagePath);
                var cleanPath = imagePath.TrimStart('/');
                
                // Generate srcset for common responsive breakpoints
                var srcSetItems = new[]
                {
                    $"{GetImageUrl(cleanPath, 480)} 480w",
                    $"{GetImageUrl(cleanPath, 768)} 768w",
                    $"{GetImageUrl(cleanPath, 1024)} 1024w",
                    $"{GetImageUrl(cleanPath, 1440)} 1440w",
                    $"{GetImageUrl(cleanPath, 1920)} 1920w"
                };
                
                return string.Join(", ", srcSetItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating responsive srcset for {ImagePath}", imagePath);
                return GetImageUrl(imagePath);
            }
        }

        public string GetHeroImageUrl(string imagePath)
        {
            return GetImageUrl(imagePath, 1920, 1080, 90);
        }

        public string GetThumbnailUrl(string imagePath, int size = 150)
        {
            return GetImageUrl(imagePath, size, size, 80);
        }

        public bool ImageExists(string imagePath)
        {
            try
            {
                var cleanPath = imagePath.TrimStart('/');
                return _imageMetadataCache.ContainsKey(cleanPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if image exists: {ImagePath}", imagePath);
                return false;
            }
        }

        public ImageMetadata? GetImageMetadata(string imagePath)
        {
            try
            {
                var cleanPath = imagePath.TrimStart('/');
                return _imageMetadataCache.TryGetValue(cleanPath, out var metadata) ? metadata : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting image metadata for {ImagePath}", imagePath);
                return null;
            }
        }

        private void InitializeImageMetadata()
        {
            // Initialize with known images - in a production app, this would scan the images folder
            _imageMetadataCache["hero-tyres.jpg"] = new ImageMetadata
            {
                FileName = "hero-tyres.jpg",
                ContentType = "image/jpeg",
                Width = 1920,
                Height = 1080,
                Alt = "Professional tyre fitting service",
                FileSize = 245760, // Estimated
                LastModified = DateTime.UtcNow.AddDays(-30)
            };

            _imageMetadataCache["placeholder.svg"] = new ImageMetadata
            {
                FileName = "placeholder.svg",
                ContentType = "image/svg+xml",
                Width = 400,
                Height = 300,
                Alt = "Placeholder image",
                FileSize = 2048,
                LastModified = DateTime.UtcNow.AddDays(-30)
            };

            // Add more service-related images
            var serviceImages = new[]
            {
                ("tyre-fitting.jpg", "Professional tyre fitting service"),
                ("wheel-alignment.jpg", "Precision wheel alignment service"),
                ("tyre-repair.jpg", "Expert tyre repair and patching"),
                ("mobile-service.jpg", "Mobile tyre fitting at your location"),
                ("tyre-balancing.jpg", "Computerized wheel balancing"),
                ("emergency-service.jpg", "24/7 emergency tyre service"),
                ("commercial-tyres.jpg", "Commercial vehicle tyre service"),
                ("performance-tyres.jpg", "High-performance tyre installation")
            };

            foreach (var (fileName, alt) in serviceImages)
            {
                _imageMetadataCache[fileName] = new ImageMetadata
                {
                    FileName = fileName,
                    ContentType = "image/jpeg",
                    Width = 800,
                    Height = 600,
                    Alt = alt,
                    FileSize = 102400, // Estimated
                    LastModified = DateTime.UtcNow.AddDays(-15)
                };
            }
        }

        private string GetFallbackImageUrl()
        {
            return GetImageUrl("placeholder.svg");
        }
    }
}
