using ProTyres.Web.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Models.Dto
{
    public class BookingRequestDto
    {
        [Required(ErrorMessage = "Service selection is required")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postcode is required")]
        [StringLength(10, ErrorMessage = "Postcode cannot exceed 10 characters")]
        public string CustomerPostcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preferred date and time is required")]
        public DateTime PreferredDateTime { get; set; }

        [Required(ErrorMessage = "Vehicle registration is required")]
        [StringLength(10, MinimumLength = 2, ErrorMessage = "Vehicle registration must be between 2 and 10 characters")]
        public string VehicleRegistration { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle type is required")]
        public VehicleType VehicleType { get; set; }

        [StringLength(20, ErrorMessage = "Vehicle make cannot exceed 20 characters")]
        public string? VehicleMake { get; set; }

        [StringLength(20, ErrorMessage = "Vehicle model cannot exceed 20 characters")]
        public string? VehicleModel { get; set; }

        [Range(1950, 2030, ErrorMessage = "Please enter a valid vehicle year between 1950 and 2030")]
        public int? VehicleYear { get; set; }

        [StringLength(500, ErrorMessage = "Additional notes cannot exceed 500 characters")]
        public string? AdditionalNotes { get; set; }

        public bool IsEmergencyService { get; set; } = false;

        public bool AcceptTermsAndConditions { get; set; } = false;

        public bool OptInMarketing { get; set; } = false;
    }

    public enum VehicleType
    {
        Car = 1,
        Van = 2,
        Motorcycle = 3,
        Truck = 4,
        Bus = 5
    }
}
