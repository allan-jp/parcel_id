namespace Parcel.Infrastructure.Geocoding.Models;

public class NominatimResponse
{
    public string PlaceId { get; set; } = string.Empty;
    public string Lat { get; set; } = string.Empty;
    public string Lon { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public NominatimAddress? Address { get; set; }
}

public class NominatimAddress
{
    public string? HouseNumber { get; set; }
    public string? Road { get; set; }
    public string? City { get; set; }
    public string? County { get; set; }
    public string? State { get; set; }
    public string? Postcode { get; set; }
    public string? CountryCode { get; set; }
}
