using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ProTyres.Web;
using ProTyres.Web.Services;
using ProTyres.Web.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HTTP Client configuration
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
});

// Core service registrations following DI patterns
builder.Services.AddScoped<IApiService, ApiService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IDeviceService, DeviceService>();

// Navigation services
builder.Services.AddScoped<INavigationService, NavigationService>();

// State management services
builder.Services.AddScoped<IAppStateService, AppStateService>();

// Form and validation services
builder.Services.AddScoped<IFormValidationService, FormValidationService>();

// Configuration service
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();

// Error handling service
builder.Services.AddScoped<IErrorHandlingService, ErrorHandlingService>();

// Business logic service
builder.Services.AddScoped<IBusinessLogicService, BusinessLogicService>();

// Image management service
builder.Services.AddScoped<IImageService, ImageService>();

// Logging services
builder.Services.AddLogging();

// JSON serialization options
builder.Services.Configure<JsonSerializerOptions>(options =>
{
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.PropertyNameCaseInsensitive = true;
    options.WriteIndented = builder.HostEnvironment.IsDevelopment();
    options.Converters.Add(new JsonStringEnumConverter());
});

await builder.Build().RunAsync();
