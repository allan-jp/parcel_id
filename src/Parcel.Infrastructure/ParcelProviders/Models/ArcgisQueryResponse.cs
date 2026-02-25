using System.Text.Json;
using System.Text.Json.Serialization;

namespace Parcel.Infrastructure.ParcelProviders.Models;

public class ArcgisQueryResponse
{
    [JsonPropertyName("features")]
    public List<ArcgisFeature>? Features { get; set; }
}

public class ArcgisFeature
{
    [JsonPropertyName("attributes")]
    public Dictionary<string, JsonElement> Attributes { get; set; } = new();
}
