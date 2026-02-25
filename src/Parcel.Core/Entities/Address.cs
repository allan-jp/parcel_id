namespace Parcel.Core.Entities;

public record Address
{
    public string StreetAddress { get; init; } = string.Empty;
    public string? City { get; init; }
    public string? State { get; init; }
    public string? ZipCode { get; init; }
    public string? County { get; init; }

    public string FullAddress =>
        string.Join(", ", new[] { StreetAddress, City, State, ZipCode }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
}
