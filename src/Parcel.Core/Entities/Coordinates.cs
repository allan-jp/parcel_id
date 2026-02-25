namespace Parcel.Core.Entities;

public record Coordinates
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string? DisplayName { get; init; }
    public string? Country { get; init; }
    public string? State { get; init; }
    public string? County { get; init; }
}
