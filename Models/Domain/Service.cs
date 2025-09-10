using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Models.Domain;

public class Service
{
    [Required]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public List<string> Features { get; set; } = new();
    
    [Required]
    [StringLength(50)]
    public string Price { get; set; } = string.Empty;
    
    [Required]
    [Range(15, 480)] // 15 minutes to 8 hours
    public int EstimatedDurationMinutes { get; set; }
    
    public string Category { get; set; } = string.Empty;
    public bool IsPopular { get; set; }
    public bool IsAvailable { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
