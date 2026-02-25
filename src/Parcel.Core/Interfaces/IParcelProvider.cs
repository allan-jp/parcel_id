using Parcel.Core.Entities;

namespace Parcel.Core.Interfaces;

public interface IParcelProvider
{
    string SupportedCounty { get; }
    string[] SupportedStates { get; }
    bool SupportsCounty(string county, string state);
    Task<ParcelInfo?> GetParcelInfoAsync(Address address, Coordinates coordinates, CancellationToken cancellationToken = default);
}
