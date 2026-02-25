using Parcel.Core.Entities;
using Parcel.Core.Interfaces;

namespace Parcel.Application.Services;

public class AddressLookupService
{
    private readonly IGeocodingService _geocodingService;
    private readonly IElevationService _elevationService;
    private readonly IEnumerable<IParcelProvider> _parcelProviders;

    public AddressLookupService(
        IGeocodingService geocodingService,
        IElevationService elevationService,
        IEnumerable<IParcelProvider> parcelProviders)
    {
        _geocodingService = geocodingService;
        _elevationService = elevationService;
        _parcelProviders = parcelProviders;
    }

    public async Task<AddressResult> LookupAddressAsync(Address address, CancellationToken cancellationToken = default)
    {
        var result = new AddressResult { OriginalAddress = address };
        var errors = new List<string>();
        var warnings = new List<string>();

        try
        {
            // Step 1: Geocode the address
            var coordinates = await _geocodingService.GeocodeAsync(address, cancellationToken);

            if (coordinates is null)
            {
                errors.Add("Failed to geocode address");
                return result with { Errors = errors };
            }

            result = result with { Coordinates = coordinates };

            // Step 2: Get elevation
            try
            {
                var elevation = await _elevationService.GetElevationAsync(
                    coordinates.Latitude,
                    coordinates.Longitude,
                    cancellationToken);

                if (elevation is not null)
                {
                    result = result with { Elevation = elevation };
                }
                else
                {
                    warnings.Add("Failed to retrieve elevation data");
                }
            }
            catch (Exception ex)
            {
                warnings.Add($"Elevation lookup failed: {ex.Message}");
            }

            // Step 3: Get parcel information
            try
            {
                var provider = FindParcelProvider(coordinates, address);

                if (provider is not null)
                {
                    var parcelInfo = await provider.GetParcelInfoAsync(address, coordinates, cancellationToken);

                    if (parcelInfo is not null)
                    {
                        result = result with { Parcel = parcelInfo };
                    }
                    else
                    {
                        warnings.Add("No parcel information found for this location");
                    }
                }
                else
                {
                    warnings.Add("No parcel provider available for this county/state");
                }
            }
            catch (Exception ex)
            {
                warnings.Add($"Parcel lookup failed: {ex.Message}");
            }

            return result with { Warnings = warnings };
        }
        catch (Exception ex)
        {
            errors.Add($"Address lookup failed: {ex.Message}");
            return result with { Errors = errors };
        }
    }

    private IParcelProvider? FindParcelProvider(Coordinates coordinates, Address address)
    {
        // Try to match by county from coordinates first
        var county = coordinates.County ?? address.County;
        var state = coordinates.State ?? address.State;

        if (!string.IsNullOrWhiteSpace(county) && !string.IsNullOrWhiteSpace(state))
        {
            var provider = _parcelProviders.FirstOrDefault(p => p.SupportsCounty(county, state));
            if (provider is not null) return provider;
        }

        return null;
    }
}
