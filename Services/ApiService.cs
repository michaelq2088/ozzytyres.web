using System.Net.Http.Json;
using System.Text.Json;
using ProTyres.Web.Models.DTOs;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

/// <summary>
/// Implementation of API service for HTTP communication
/// </summary>
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Making GET request to {Endpoint}", endpoint);
            var response = await _httpClient.GetAsync(endpoint, cancellationToken);
            response.EnsureSuccessStatusCode();
            
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET request failed for {Endpoint}", endpoint);
            throw;
        }
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Making POST request to {Endpoint}", endpoint);
            var response = await _httpClient.PostAsJsonAsync(endpoint, data, _jsonOptions, cancellationToken);
            response.EnsureSuccessStatusCode();
            
            return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST request failed for {Endpoint}", endpoint);
            throw;
        }
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest data, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Making PUT request to {Endpoint}", endpoint);
            var response = await _httpClient.PutAsJsonAsync(endpoint, data, _jsonOptions, cancellationToken);
            response.EnsureSuccessStatusCode();
            
            return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PUT request failed for {Endpoint}", endpoint);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Making DELETE request to {Endpoint}", endpoint);
            var response = await _httpClient.DeleteAsync(endpoint, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE request failed for {Endpoint}", endpoint);
            return false;
        }
    }

    public async Task<ContactResponse> SubmitContactFormAsync(ContactFormDto contactForm, CancellationToken cancellationToken = default)
    {
        try
        {
            // For demo purposes, simulate API call with delay
            await Task.Delay(1500, cancellationToken);
            
            _logger.LogInformation("Contact form submitted by {Name} ({Email})", contactForm.Name, contactForm.Email);
            
            // Simulate successful response
            return new ContactResponse
            {
                Success = true,
                Message = "Thank you for your inquiry. We'll get back to you within 24 hours.",
                ReferenceNumber = $"CNT-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit contact form");
            return new ContactResponse
            {
                Success = false,
                Message = "Sorry, there was an error submitting your form. Please try again or call us directly."
            };
        }
    }

    public async Task<BookingResponse> SubmitBookingAsync(BookingRequestDto booking, CancellationToken cancellationToken = default)
    {
        try
        {
            // For demo purposes, simulate API call with delay
            await Task.Delay(2000, cancellationToken);
            
            _logger.LogInformation("Booking request submitted by {Customer} for {Service}", booking.CustomerName, booking.ServiceType);
            
            // Simulate successful response
            return new BookingResponse
            {
                Success = true,
                Message = "Your booking request has been received. We'll confirm your appointment shortly.",
                BookingReference = $"BK-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}",
                ConfirmedDate = booking.PreferredDate,
                ConfirmedTime = booking.PreferredTime ?? "09:00",
                EstimatedCost = GetEstimatedCost(booking.ServiceType)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit booking request");
            return new BookingResponse
            {
                Success = false,
                Message = "Sorry, there was an error processing your booking. Please try again or call us directly."
            };
        }
    }

    private static decimal GetEstimatedCost(string serviceType)
    {
        return serviceType.ToLowerInvariant() switch
        {
            var s when s.Contains("fitting") => 45.00m,
            var s when s.Contains("alignment") => 35.00m,
            var s when s.Contains("balancing") => 25.00m,
            var s when s.Contains("puncture") => 15.00m,
            var s when s.Contains("health") => 0.00m,
            _ => 50.00m
        };
    }
}
