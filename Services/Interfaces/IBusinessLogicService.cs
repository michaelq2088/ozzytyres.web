using ProTyres.Web.Models.Domain;
using ProTyres.Web.Models.Dto;

namespace ProTyres.Web.Services.Interfaces
{
    public interface IBusinessLogicService
    {
        Task<ServiceResult<IEnumerable<Service>>> GetServicesAsync();
        Task<ServiceResult<Service>> GetServiceByIdAsync(int serviceId);
        Task<ServiceResult<Booking>> CreateBookingAsync(BookingRequestDto bookingRequest);
        Task<ServiceResult<Booking>> GetBookingByIdAsync(int bookingId);
        Task<ServiceResult<IEnumerable<Booking>>> GetBookingsByCustomerAsync(string customerEmail);
        Task<ServiceResult<bool>> CancelBookingAsync(int bookingId, string reason);
        Task<ServiceResult<decimal>> CalculateServicePriceAsync(int serviceId, VehicleType vehicleType, string postcode);
        Task<ServiceResult<IEnumerable<DateTime>>> GetAvailableTimeSlotsAsync(DateTime date, int serviceId);
        Task<ServiceResult<bool>> ValidateBookingDetailsAsync(BookingRequestDto bookingRequest);
    }

    public class ServiceResult<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ErrorCode { get; set; }

        public static ServiceResult<T> Success(T data) => new()
        {
            IsSuccess = true,
            Data = data
        };

        public static ServiceResult<T> Failure(string errorMessage, string? errorCode = null) => new()
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ErrorCode = errorCode
        };
    }
}
