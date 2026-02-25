namespace Parcel.Infrastructure.Geocoding;

public class NominatimOptions
{
    public const string SectionName = "Nominatim";
    public string BaseUrl { get; set; } = "https://nominatim.openstreetmap.org";
    public string UserAgent { get; set; } = "ParcelCLI/1.0";
    public string ContactEmail { get; set; } = string.Empty;
}
