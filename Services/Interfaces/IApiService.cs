using ProTyres.Web.Models.DTOs;

namespace ProTyres.Web.Services.Interfaces;

/// <summary>
/// Service for API communication and HTTP requests
/// </summary>
public interface IApiService
{
    /// <summary>
    /// Sends a GET request to the specified endpoint
    /// </summary>
    Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sends a POST request to the specified endpoint
    /// </summary>
    Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sends a PUT request to the specified endpoint
    /// </summary>
    Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest data, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sends a DELETE request to the specified endpoint
    /// </summary>
    Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sends a contact form submission
    /// </summary>
    Task<ContactResponse> SubmitContactFormAsync(ContactFormDto contactForm, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Submits a service booking request
    /// </summary>
    Task<BookingResponse> SubmitBookingAsync(BookingRequestDto booking, CancellationToken cancellationToken = default);
}
