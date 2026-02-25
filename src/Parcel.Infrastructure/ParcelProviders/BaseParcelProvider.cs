using Parcel.Core.Entities;
using Parcel.Core.Interfaces;

namespace Parcel.Infrastructure.ParcelProviders;

public abstract class BaseParcelProvider : IParcelProvider
{
    protected readonly HttpClient _httpClient;

    protected BaseParcelProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public abstract string SupportedCounty { get; }
    public abstract string[] SupportedStates { get; }

    public virtual bool SupportsCounty(string county, string state)
    {
        var normalizedCounty = county.ToLowerInvariant().Trim();
        var normalizedState = state.ToLowerInvariant().Trim();

        return normalizedCounty.Contains(SupportedCounty) &&
               SupportedStates.Any(s => normalizedState.Contains(s.ToLowerInvariant()));
    }

    public async Task<ParcelInfo?> GetParcelInfoAsync(Address address, Coordinates coordinates, CancellationToken cancellationToken = default)
    {
        return await QueryParcelAsync(address, coordinates, cancellationToken);
    }

    protected abstract Task<ParcelInfo?> QueryParcelAsync(Address address, Coordinates coordinates, CancellationToken cancellationToken);
}
