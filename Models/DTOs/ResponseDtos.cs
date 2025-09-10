namespace ProTyres.Web.Models.DTOs;

/// <summary>
/// Response for contact form submissions
/// </summary>
public class ContactResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public DateTime ResponseTime { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Response for booking requests
/// </summary>
public class BookingResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? BookingReference { get; set; }
    public DateTime? ConfirmedDate { get; set; }
    public string? ConfirmedTime { get; set; }
    public decimal? EstimatedCost { get; set; }
    public DateTime ResponseTime { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Service information model
/// </summary>
public class ServiceInfo
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public string PriceRange { get; set; } = string.Empty;
    public TimeSpan EstimatedDuration { get; set; }
    public bool AvailableMobile { get; set; }
    public string Category { get; set; } = string.Empty;
}
