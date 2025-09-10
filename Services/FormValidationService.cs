using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using ProTyres.Web.Services.Interfaces;

namespace ProTyres.Web.Services;

public class FormValidationService : IFormValidationService
{
    private readonly ILogger<FormValidationService> _logger;
    
    private readonly Regex _emailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private readonly Regex _phoneRegex = new(@"^(\+44\s?7\d{3}|\(?07\d{3}\)?)\s?\d{3}\s?\d{3}$", RegexOptions.Compiled);
    private readonly Regex _postcodeRegex = new(@"^[A-Z]{1,2}[0-9][A-Z0-9]?\s?[0-9][ABD-HJLNP-UW-Z]{2}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public FormValidationService(ILogger<FormValidationService> logger)
    {
        _logger = logger;
    }

    public async Task<ValidationResult[]> ValidateAsync<T>(T model) where T : class
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);

        try
        {
            Validator.TryValidateObject(model, validationContext, validationResults, true);
            _logger.LogDebug("Validation completed for {ModelType} with {ErrorCount} errors", 
                typeof(T).Name, validationResults.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during model validation");
            validationResults.Add(new ValidationResult("Validation error occurred"));
        }

        return await Task.FromResult(validationResults.ToArray());
    }

    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
            
        return _emailRegex.IsMatch(email);
    }

    public bool IsValidPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;
            
        return _phoneRegex.IsMatch(phoneNumber);
    }

    public bool IsValidPostcode(string postcode)
    {
        if (string.IsNullOrWhiteSpace(postcode))
            return false;
            
        return _postcodeRegex.IsMatch(postcode);
    }

    public string? GetValidationMessage(string fieldName, object? value, ValidationAttribute[] attributes)
    {
        foreach (var attribute in attributes)
        {
            if (!attribute.IsValid(value))
            {
                return attribute.ErrorMessage ?? $"{fieldName} is invalid";
            }
        }
        
        return null;
    }
}
