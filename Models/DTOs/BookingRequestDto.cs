using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Models.DTOs;

/// <summary>
/// Data transfer object for service booking requests
/// </summary>
public class BookingRequestDto
{
    [Required(ErrorMessage = "Name is required")]
    public string CustomerName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;
    
    // Alternative property name for forms compatibility
    public string CustomerEmail 
    { 
        get => Email; 
        set => Email = value; 
    }
    
    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;
    
    // Alternative property name for forms compatibility
    public string CustomerPhone 
    { 
        get => Phone; 
        set => Phone = value; 
    }
    
    [Required(ErrorMessage = "Vehicle make is required")]
    public string VehicleMake { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Vehicle model is required")]
    public string VehicleModel { get; set; } = string.Empty;
    
    [Range(1900, 2030, ErrorMessage = "Please enter a valid year")]
    public int VehicleYear { get; set; }
    
    public string? VehicleRegistration { get; set; }
    
    [Required(ErrorMessage = "Please select a service")]
    public string ServiceType { get; set; } = string.Empty;
    
    // Alternative property for service ID
    public int ServiceId { get; set; }
    
    [Required(ErrorMessage = "Please select a preferred date")]
    public DateTime PreferredDate { get; set; }
    
    // Alternative property name for forms compatibility
    public DateTime RequestedDate 
    { 
        get => PreferredDate; 
        set => PreferredDate = value; 
    }
    
    public string? PreferredTime { get; set; }
    
    // Alternative property name for forms compatibility
    public string? RequestedTime 
    { 
        get => PreferredTime; 
        set => PreferredTime = value; 
    }
    
    public string? AdditionalNotes { get; set; }
    
    // Alternative property name for forms compatibility
    public string? Notes 
    { 
        get => AdditionalNotes; 
        set => AdditionalNotes = value; 
    }
    
    public bool IsMobileService { get; set; }
    
    public string? Address { get; set; }
    
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}
