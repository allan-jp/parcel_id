using System.Globalization;
using System.Text.Json;
using CoreEntities = Parcel.Core.Entities;
using Parcel.Core.Interfaces;
using Parcel.Infrastructure.Elevation.Models;

namespace Parcel.Infrastructure.Elevation;

public class UsgsElevationService : IElevationService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://epqs.nationalmap.gov/v1/json";

    public UsgsElevationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CoreEntities.Elevation?> GetElevationAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        try
        {
            var parameters = new Dictionary<string, string>
            {
                ["x"] = longitude.ToString("F6", CultureInfo.InvariantCulture),
                ["y"] = latitude.ToString("F6", CultureInfo.InvariantCulture),
                ["units"] = "Meters",
                ["output"] = "JSON"
            };

            var query = string.Join("&", parameters.Select(kvp =>
                $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));
            var url = $"{BaseUrl}?{query}";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var usgsResponse = JsonSerializer.Deserialize<UsgsElevationResponse>(json, options);

            var elevationValue = usgsResponse?.USGS_Elevation_Point_Query_Service?.Elevation_Query?.Elevation;
            if (elevationValue is null) return null;

            return new CoreEntities.Elevation
            {
                Value = elevationValue.Value,
                Unit = CoreEntities.ElevationUnit.Meters,
                ElevationInMeters = elevationValue.Value,
                Source = "USGS EPQS",
                VerticalDatum = "NAVD88"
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
}
