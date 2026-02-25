using Parcel.Core.Entities;

namespace Parcel.Core.Interfaces;

public interface IGeocodingService
{
    Task<Coordinates?> GeocodeAsync(Address address, CancellationToken cancellationToken = default);
}
