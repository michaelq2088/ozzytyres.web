using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Models.Domain;

public class Booking
{
    [Required]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CustomerName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;
    
    [Required]
    [Phone]
    public string CustomerPhone { get; set; } = string.Empty;
    
    [Required]
    public string ServiceId { get; set; } = string.Empty;
    
    [Required]
    public DateTime RequestedDate { get; set; }
    
    [Required]
    public TimeSpan RequestedTime { get; set; }
    
    [StringLength(20)]
    public string VehicleRegistration { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string VehicleMake { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string VehicleModel { get; set; } = string.Empty;
    
    [Range(1900, 2030)]
    public int? VehicleYear { get; set; }
    
    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;
    
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Service? Service { get; set; }
}

public enum BookingStatus
{
    Pending = 0,
    Confirmed = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4,
    NoShow = 5
}
