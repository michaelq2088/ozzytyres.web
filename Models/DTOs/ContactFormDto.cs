using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Models.DTOs;

/// <summary>
/// Data transfer object for contact form submissions
/// </summary>
public class ContactFormDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string? Phone { get; set; }
    
    [Required(ErrorMessage = "Please select a service")]
    public string ServiceType { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Message is required")]
    [StringLength(1000, ErrorMessage = "Message must be less than 1000 characters")]
    public string Message { get; set; } = string.Empty;
    
    public DateTime? PreferredDate { get; set; }
    
    public bool IsUrgent { get; set; }
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
