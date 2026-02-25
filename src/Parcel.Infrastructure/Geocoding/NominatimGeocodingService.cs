using System.Text.Json;
using System.Text.Json.Serialization;
using Parcel.Core.Entities;
using Parcel.Core.Interfaces;
using Parcel.Infrastructure.Geocoding.Models;

namespace Parcel.Infrastructure.Geocoding;

public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly NominatimOptions _options;

    public NominatimGeocodingService(HttpClient httpClient, NominatimOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<Coordinates?> GeocodeAsync(Address address, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = BuildQuery(address);
            var url = $"{_options.BaseUrl}/search?{query}";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };
            var results = JsonSerializer.Deserialize<List<NominatimResponse>>(json, options);

            var firstResult = results?.FirstOrDefault();
            if (firstResult is null) return null;

            return new Coordinates
            {
                Latitude = double.Parse(firstResult.Lat),
                Longitude = double.Parse(firstResult.Lon),
                DisplayName = firstResult.DisplayName,
                Country = firstResult.Address?.CountryCode,
                State = firstResult.Address?.State,
                County = firstResult.Address?.County
            };
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private string BuildQuery(Address address)
    {
        var parameters = new Dictionary<string, string>
        {
            ["q"] = address.FullAddress,
            ["format"] = "jsonv2",
            ["addressdetails"] = "1",
            ["limit"] = "1",
            ["countrycodes"] = "us"
        };

        return string.Join("&", parameters.Select(kvp =>
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
    }
}
