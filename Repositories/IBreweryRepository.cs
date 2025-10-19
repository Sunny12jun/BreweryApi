using BreweryApi.Models;

namespace BreweryApi.Repositories;

public interface IBreweryRepository
{
    /// <summary>
    /// Get breweries from cache or load from external API.
    /// </summary>
    Task<IEnumerable<OpenBreweryDto>> GetAllOpenBreweriesAsync(CancellationToken ct = default);
}
