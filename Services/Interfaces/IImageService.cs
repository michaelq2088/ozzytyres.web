namespace ProTyres.Web.Services.Interfaces
{
    /// <summary>
    /// Service for managing image assets and optimization
    /// </summary>
    public interface IImageService
    {
        /// <summary>
        /// Get the URL for an image with optional size parameters
        /// </summary>
        /// <param name="imagePath">Path to the image relative to wwwroot/images</param>
        /// <param name="width">Optional width for responsive images</param>
        /// <param name="height">Optional height for responsive images</param>
        /// <param name="quality">Image quality (1-100)</param>
        /// <returns>Image URL</returns>
        string GetImageUrl(string imagePath, int? width = null, int? height = null, int quality = 85);
        
        /// <summary>
        /// Get a responsive image srcset for different screen sizes
        /// </summary>
        /// <param name="imagePath">Path to the image</param>
        /// <returns>Srcset attribute value</returns>
        string GetResponsiveImageSrcSet(string imagePath);
        
        /// <summary>
        /// Get optimized image URL for hero sections
        /// </summary>
        /// <param name="imagePath">Path to the image</param>
        /// <returns>Optimized image URL</returns>
        string GetHeroImageUrl(string imagePath);
        
        /// <summary>
        /// Get thumbnail image URL
        /// </summary>
        /// <param name="imagePath">Path to the image</param>
        /// <param name="size">Thumbnail size (default 150)</param>
        /// <returns>Thumbnail image URL</returns>
        string GetThumbnailUrl(string imagePath, int size = 150);
        
        /// <summary>
        /// Check if image exists
        /// </summary>
        /// <param name="imagePath">Path to the image</param>
        /// <returns>True if image exists</returns>
        bool ImageExists(string imagePath);
        
        /// <summary>
        /// Get image metadata
        /// </summary>
        /// <param name="imagePath">Path to the image</param>
        /// <returns>Image metadata</returns>
        ImageMetadata? GetImageMetadata(string imagePath);
    }
    
    /// <summary>
    /// Image metadata information
    /// </summary>
    public class ImageMetadata
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public DateTime LastModified { get; set; }
        public string Alt { get; set; } = string.Empty;
    }
}
