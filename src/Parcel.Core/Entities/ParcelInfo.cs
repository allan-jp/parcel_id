namespace Parcel.Core.Entities;

public record ParcelInfo
{
    public string ParcelId { get; init; } = string.Empty;
    public string County { get; init; } = string.Empty;
    public string? State { get; init; }
    public Dictionary<string, object> Attributes { get; init; } = new();
}
