namespace Parcel.Core.Entities;

public record Elevation
{
    public double Value { get; init; }
    public ElevationUnit Unit { get; init; }
    public double? ElevationInMeters { get; init; }
    public string? Source { get; init; }
    public string? VerticalDatum { get; init; }
}

public enum ElevationUnit
{
    Meters,
    Feet
}
