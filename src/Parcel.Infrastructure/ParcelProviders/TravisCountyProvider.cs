using System.Text.Json;
using Parcel.Core.Entities;
using Parcel.Infrastructure.ParcelProviders.Models;

namespace Parcel.Infrastructure.ParcelProviders;

public class TravisCountyProvider : BaseParcelProvider
{
    private const string BaseUrl = "https://taxmaps.traviscountytx.gov/arcgis/rest/services/Parcels/MapServer/0/query";

    public TravisCountyProvider(HttpClient httpClient) : base(httpClient)
    {
    }

    public override string SupportedCounty => "travis";
    public override string[] SupportedStates => new[] { "TX", "texas" };

    protected override async Task<ParcelInfo?> QueryParcelAsync(Address address, Coordinates coordinates, CancellationToken cancellationToken)
    {
        try
        {
            var parameters = new Dictionary<string, string>
            {
                ["geometry"] = $"{{\"x\":{coordinates.Longitude},\"y\":{coordinates.Latitude}}}",
                ["geometryType"] = "esriGeometryPoint",
                ["inSR"] = "4326",
                ["spatialRel"] = "esriSpatialRelContains",
                ["outFields"] = "PROP_ID,PROP_ADDR,CAD_ID",
                ["returnGeometry"] = "false",
                ["f"] = "json"
            };

            var query = string.Join("&", parameters.Select(kvp =>
                $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));
            var url = $"{BaseUrl}?{query}";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var arcgisResponse = JsonSerializer.Deserialize<ArcgisQueryResponse>(json, options);

            if (arcgisResponse?.Features?.Any() != true) return null;

            var attributes = arcgisResponse.Features.First().Attributes;
            var parcelId = GetStringValue(attributes, "CAD_ID") ??
                          GetStringValue(attributes, "PROP_ID") ??
                          "Unknown";

            return new ParcelInfo
            {
                ParcelId = parcelId,
                County = "Travis County",
                State = "TX",
                Attributes = ConvertAttributes(attributes)
            };
        }
        catch
        {
            return null;
        }
    }

    private static string? GetStringValue(Dictionary<string, JsonElement> attributes, string key)
    {
        if (!attributes.TryGetValue(key, out var element)) return null;
        if (element.ValueKind == JsonValueKind.String) return element.GetString();
        if (element.ValueKind == JsonValueKind.Number) return element.ToString();
        return null;
    }

    private static Dictionary<string, object> ConvertAttributes(Dictionary<string, JsonElement> attributes)
    {
        var result = new Dictionary<string, object>();
        foreach (var kvp in attributes)
        {
            result[kvp.Key] = kvp.Value.ValueKind switch
            {
                JsonValueKind.String => kvp.Value.GetString() ?? string.Empty,
                JsonValueKind.Number => kvp.Value.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => string.Empty,
                _ => kvp.Value.ToString()
            };
        }
        return result;
    }
}
