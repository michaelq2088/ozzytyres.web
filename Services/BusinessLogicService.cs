using Microsoft.Extensions.Logging;
using ProTyres.Web.Models.Domain;
using ProTyres.Web.Models.Dto;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services
{
    public class BusinessLogicService : IBusinessLogicService
    {
        private readonly IApiService _apiService;
        private readonly IErrorHandlingService _errorHandlingService;
        private readonly IFormValidationService _validationService;
        private readonly ILogger<BusinessLogicService> _logger;

        public BusinessLogicService(
            IApiService apiService,
            IErrorHandlingService errorHandlingService,
            IFormValidationService validationService,
            ILogger<BusinessLogicService> logger)
        {
            _apiService = apiService;
            _errorHandlingService = errorHandlingService;
            _validationService = validationService;
            _logger = logger;
        }

        public async Task<ServiceResult<IEnumerable<Service>>> GetServicesAsync()
        {
            try
            {
                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var services = await _apiService.GetAsync<IEnumerable<Service>>("api/services");
                    return ServiceResult<IEnumerable<Service>>.Success(services ?? new List<Service>());
                }, context: "GetServicesAsync");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, "GetServicesAsync");
                return ServiceResult<IEnumerable<Service>>.Failure(
                    "Failed to retrieve services. Please try again later.", "SERVICE_RETRIEVAL_ERROR");
            }
        }

        public async Task<ServiceResult<Service>> GetServiceByIdAsync(int serviceId)
        {
            try
            {
                if (serviceId <= 0)
                {
                    return ServiceResult<Service>.Failure("Invalid service ID", "INVALID_SERVICE_ID");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var service = await _apiService.GetAsync<Service>($"api/services/{serviceId}");
                    return service != null 
                        ? ServiceResult<Service>.Success(service)
                        : ServiceResult<Service>.Failure("Service not found", "SERVICE_NOT_FOUND");
                }, context: $"GetServiceByIdAsync - ServiceId: {serviceId}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"GetServiceByIdAsync - ServiceId: {serviceId}");
                return ServiceResult<Service>.Failure(
                    "Failed to retrieve service details. Please try again later.", "SERVICE_RETRIEVAL_ERROR");
            }
        }

        public async Task<ServiceResult<Booking>> CreateBookingAsync(BookingRequestDto bookingRequest)
        {
            try
            {
                // Validate booking details first
                var validationResult = await ValidateBookingDetailsAsync(bookingRequest);
                if (!validationResult.IsSuccess)
                {
                    return ServiceResult<Booking>.Failure(validationResult.ErrorMessage!, validationResult.ErrorCode);
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var booking = await _apiService.PostAsync<BookingRequestDto, Booking>("api/bookings", bookingRequest);
                    return booking != null 
                        ? ServiceResult<Booking>.Success(booking)
                        : ServiceResult<Booking>.Failure("Failed to create booking", "BOOKING_CREATION_ERROR");
                }, context: "CreateBookingAsync");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, "CreateBookingAsync");
                return ServiceResult<Booking>.Failure(
                    "Failed to create booking. Please try again later.", "BOOKING_CREATION_ERROR");
            }
        }

        public async Task<ServiceResult<Booking>> GetBookingByIdAsync(int bookingId)
        {
            try
            {
                if (bookingId <= 0)
                {
                    return ServiceResult<Booking>.Failure("Invalid booking ID", "INVALID_BOOKING_ID");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var booking = await _apiService.GetAsync<Booking>($"api/bookings/{bookingId}");
                    return booking != null 
                        ? ServiceResult<Booking>.Success(booking)
                        : ServiceResult<Booking>.Failure("Booking not found", "BOOKING_NOT_FOUND");
                }, context: $"GetBookingByIdAsync - BookingId: {bookingId}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"GetBookingByIdAsync - BookingId: {bookingId}");
                return ServiceResult<Booking>.Failure(
                    "Failed to retrieve booking details. Please try again later.", "BOOKING_RETRIEVAL_ERROR");
            }
        }

        public async Task<ServiceResult<IEnumerable<Booking>>> GetBookingsByCustomerAsync(string customerEmail)
        {
            try
            {
                if (!_validationService.IsValidEmail(customerEmail))
                {
                    return ServiceResult<IEnumerable<Booking>>.Failure("Invalid email address", "INVALID_EMAIL");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var bookings = await _apiService.GetAsync<IEnumerable<Booking>>($"api/bookings/customer/{Uri.EscapeDataString(customerEmail)}");
                    return ServiceResult<IEnumerable<Booking>>.Success(bookings ?? new List<Booking>());
                }, context: $"GetBookingsByCustomerAsync - Email: {customerEmail}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"GetBookingsByCustomerAsync - Email: {customerEmail}");
                return ServiceResult<IEnumerable<Booking>>.Failure(
                    "Failed to retrieve customer bookings. Please try again later.", "BOOKING_RETRIEVAL_ERROR");
            }
        }

        public async Task<ServiceResult<bool>> CancelBookingAsync(int bookingId, string reason)
        {
            try
            {
                if (bookingId <= 0)
                {
                    return ServiceResult<bool>.Failure("Invalid booking ID", "INVALID_BOOKING_ID");
                }

                if (string.IsNullOrWhiteSpace(reason))
                {
                    return ServiceResult<bool>.Failure("Cancellation reason is required", "MISSING_CANCELLATION_REASON");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var request = new { BookingId = bookingId, CancellationReason = reason };
                    var result = await _apiService.PostAsync<object, bool>("api/bookings/cancel", request);
                    return ServiceResult<bool>.Success(result);
                }, context: $"CancelBookingAsync - BookingId: {bookingId}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"CancelBookingAsync - BookingId: {bookingId}");
                return ServiceResult<bool>.Failure(
                    "Failed to cancel booking. Please try again later.", "BOOKING_CANCELLATION_ERROR");
            }
        }

        public async Task<ServiceResult<decimal>> CalculateServicePriceAsync(int serviceId, VehicleType vehicleType, string postcode)
        {
            try
            {
                if (serviceId <= 0)
                {
                    return ServiceResult<decimal>.Failure("Invalid service ID", "INVALID_SERVICE_ID");
                }

                if (!_validationService.IsValidPostcode(postcode))
                {
                    return ServiceResult<decimal>.Failure("Invalid postcode format", "INVALID_POSTCODE");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var request = new { ServiceId = serviceId, VehicleType = vehicleType.ToString(), Postcode = postcode };
                    var price = await _apiService.PostAsync<object, decimal>("api/services/calculate-price", request);
                    return ServiceResult<decimal>.Success(price);
                }, context: $"CalculateServicePriceAsync - ServiceId: {serviceId}, VehicleType: {vehicleType}, Postcode: {postcode}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"CalculateServicePriceAsync - ServiceId: {serviceId}");
                return ServiceResult<decimal>.Failure(
                    "Failed to calculate service price. Please try again later.", "PRICE_CALCULATION_ERROR");
            }
        }

        public async Task<ServiceResult<IEnumerable<DateTime>>> GetAvailableTimeSlotsAsync(DateTime date, int serviceId)
        {
            try
            {
                if (date < DateTime.Today)
                {
                    return ServiceResult<IEnumerable<DateTime>>.Failure("Cannot book for past dates", "INVALID_DATE");
                }

                if (serviceId <= 0)
                {
                    return ServiceResult<IEnumerable<DateTime>>.Failure("Invalid service ID", "INVALID_SERVICE_ID");
                }

                return await _errorHandlingService.ExecuteWithRetryAsync(async () =>
                {
                    var dateString = date.ToString("yyyy-MM-dd");
                    var timeSlots = await _apiService.GetAsync<IEnumerable<DateTime>>($"api/bookings/available-slots?date={dateString}&serviceId={serviceId}");
                    return ServiceResult<IEnumerable<DateTime>>.Success(timeSlots ?? new List<DateTime>());
                }, context: $"GetAvailableTimeSlotsAsync - Date: {date:yyyy-MM-dd}, ServiceId: {serviceId}");
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, $"GetAvailableTimeSlotsAsync - Date: {date:yyyy-MM-dd}, ServiceId: {serviceId}");
                return ServiceResult<IEnumerable<DateTime>>.Failure(
                    "Failed to retrieve available time slots. Please try again later.", "TIMESLOT_RETRIEVAL_ERROR");
            }
        }

        public async Task<ServiceResult<bool>> ValidateBookingDetailsAsync(BookingRequestDto bookingRequest)
        {
            try
            {
                if (bookingRequest == null)
                {
                    return ServiceResult<bool>.Failure("Booking request cannot be null", "NULL_REQUEST");
                }

                // Validate email
                if (!_validationService.IsValidEmail(bookingRequest.CustomerEmail))
                {
                    return ServiceResult<bool>.Failure("Please enter a valid email address", "INVALID_EMAIL");
                }

                // Validate phone number
                if (!_validationService.IsValidPhoneNumber(bookingRequest.CustomerPhone))
                {
                    return ServiceResult<bool>.Failure("Please enter a valid UK phone number", "INVALID_PHONE");
                }

                // Validate postcode
                if (!_validationService.IsValidPostcode(bookingRequest.CustomerPostcode))
                {
                    return ServiceResult<bool>.Failure("Please enter a valid UK postcode", "INVALID_POSTCODE");
                }

                // Validate booking date
                if (bookingRequest.PreferredDateTime < DateTime.Now.AddHours(2))
                {
                    return ServiceResult<bool>.Failure("Booking must be at least 2 hours in advance", "INVALID_BOOKING_TIME");
                }

                // Validate service ID
                if (bookingRequest.ServiceId <= 0)
                {
                    return ServiceResult<bool>.Failure("Please select a valid service", "INVALID_SERVICE");
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(bookingRequest.CustomerName))
                {
                    return ServiceResult<bool>.Failure("Customer name is required", "MISSING_CUSTOMER_NAME");
                }

                if (string.IsNullOrWhiteSpace(bookingRequest.VehicleRegistration))
                {
                    return ServiceResult<bool>.Failure("Vehicle registration is required", "MISSING_VEHICLE_REGISTRATION");
                }

                return ServiceResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                await _errorHandlingService.LogErrorAsync(ex, "ValidateBookingDetailsAsync");
                return ServiceResult<bool>.Failure(
                    "Validation failed. Please check your details and try again.", "VALIDATION_ERROR");
            }
        }
    }
}
