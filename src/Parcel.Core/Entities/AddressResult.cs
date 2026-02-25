namespace Parcel.Core.Entities;

public record AddressResult
{
    public Address OriginalAddress { get; init; } = new();
    public Coordinates? Coordinates { get; init; }
    public Elevation? Elevation { get; init; }
    public ParcelInfo? Parcel { get; init; }
    public bool Success => Coordinates is not null;
    public List<string> Errors { get; init; } = new();
    public List<string> Warnings { get; init; } = new();
}
