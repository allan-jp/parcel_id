using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using Parcel.Application.Services;
using Parcel.Core.Entities;
using Parcel.Core.Interfaces;
using Parcel.Infrastructure.Geocoding;
using Parcel.Infrastructure.Elevation;
using Parcel.Infrastructure.ParcelProviders;

var builder = Host.CreateApplicationBuilder(args);

// Services
builder.Services
    .AddSingleton<IGeocodingService, NominatimGeocodingService>()
    .AddSingleton<IElevationService, UsgsElevationService>()
    .AddSingleton<IParcelProvider, LosAngelesCountyProvider>()
    .AddSingleton<IParcelProvider, HarrisCountyProvider>()
    .AddSingleton<IParcelProvider, TravisCountyProvider>()
    .AddSingleton<AddressLookupService>();

// HTTP Clients
builder.Services.AddHttpClient<IGeocodingService, NominatimGeocodingService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    // Nominatim requires a User-Agent that identifies the application and includes contact info
    client.DefaultRequestHeaders.Add("User-Agent", "ParcelCLI/1.0 (geocoding demo; +https://example.com/parcel-cli)");
});

builder.Services.AddHttpClient<IElevationService, UsgsElevationService>(client =>
{
    client.BaseAddress = new Uri("https://epqs.nationalmap.gov");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<IParcelProvider, LosAngelesCountyProvider>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(45);
});

builder.Services.AddHttpClient<IParcelProvider, HarrisCountyProvider>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(45);
});

builder.Services.AddHttpClient<IParcelProvider, TravisCountyProvider>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(45);
});

// Options
builder.Services.AddSingleton(new NominatimOptions
{
    BaseUrl = "https://nominatim.openstreetmap.org",
    UserAgent = "ParcelCLI/1.0",
    ContactEmail = "user@example.com" // Replace with your email for Nominatim policy
});

// Logging
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Warning);

var host = builder.Build();

// Run the application
var app = host.Services.GetRequiredService<AddressLookupService>();

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run -- \"<address>\"");
    Console.WriteLine("Example: dotnet run -- \"1600 Amphitheatre Parkway, Mountain View, CA\"");
    Environment.Exit(1);
    return;
}

var addressString = string.Join(" ", args);
var address = new Address { StreetAddress = addressString };

try
{
    var result = await app.LookupAddressAsync(address);

    if (result.Success)
    {
        Console.WriteLine("\n=== Address Lookup Results ===\n");
        Console.WriteLine($"Original Address: {result.OriginalAddress.FullAddress}");
        Console.WriteLine();

        if (result.Coordinates is not null)
        {
            Console.WriteLine("Coordinates:");
            Console.WriteLine($"  Latitude:  {result.Coordinates.Latitude:F6}");
            Console.WriteLine($"  Longitude: {result.Coordinates.Longitude:F6}");
            Console.WriteLine($"  Location:  {result.Coordinates.DisplayName}");
            Console.WriteLine();
        }

        if (result.Elevation is not null)
        {
            Console.WriteLine($"Elevation: {result.Elevation.Value:F2} {result.Elevation.Unit}");
            Console.WriteLine($"  Source: {result.Elevation.Source}");
            Console.WriteLine($"  Datum: {result.Elevation.VerticalDatum}");
            Console.WriteLine();
        }

        if (result.Parcel is not null)
        {
            Console.WriteLine($"Parcel Information:");
            Console.WriteLine($"  Parcel ID: {result.Parcel.ParcelId}");
            Console.WriteLine($"  County: {result.Parcel.County}, {result.Parcel.State}");

            if (result.Parcel.Attributes.Any())
            {
                Console.WriteLine($"  Additional Attributes:");
                foreach (var attr in result.Parcel.Attributes.Take(5))
                {
                    Console.WriteLine($"    {attr.Key}: {attr.Value}");
                }
            }
            Console.WriteLine();
        }

        if (result.Warnings.Any())
        {
            Console.WriteLine("Warnings:");
            foreach (var warning in result.Warnings)
            {
                Console.WriteLine($"  - {warning}");
            }
        }
    }
    else
    {
        Console.WriteLine("Failed to lookup address");
        foreach (var error in result.Errors)
        {
            Console.WriteLine($"  Error: {error}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Fatal error: {ex.Message}");
    Environment.Exit(1);
}

