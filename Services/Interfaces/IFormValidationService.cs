using System.ComponentModel.DataAnnotations;

namespace ProTyres.Web.Services.Interfaces;

public interface IFormValidationService
{
    Task<ValidationResult[]> ValidateAsync<T>(T model) where T : class;
    bool IsValidEmail(string email);
    bool IsValidPhoneNumber(string phoneNumber);
    bool IsValidPostcode(string postcode);
    string? GetValidationMessage(string fieldName, object? value, ValidationAttribute[] attributes);
}
