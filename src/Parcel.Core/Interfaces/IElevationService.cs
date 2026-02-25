using Parcel.Core.Entities;

namespace Parcel.Core.Interfaces;

public interface IElevationService
{
    Task<Elevation?> GetElevationAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
