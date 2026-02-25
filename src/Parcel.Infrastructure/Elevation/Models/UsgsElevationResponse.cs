namespace Parcel.Infrastructure.Elevation.Models;

public class UsgsElevationResponse
{
    public UsgsElevationPointQueryService? USGS_Elevation_Point_Query_Service { get; set; }
}

public class UsgsElevationPointQueryService
{
    public UsgsElevationQuery? Elevation_Query { get; set; }
}

public class UsgsElevationQuery
{
    public double? Elevation { get; set; }
    public string? Units { get; set; }
    public string? Source_Data { get; set; }
}
