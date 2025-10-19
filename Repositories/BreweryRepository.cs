using BreweryApi.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http;
using System.Net.Http.Json;

namespace BreweryApi.Repositories;

public class BreweryRepository : IBreweryRepository
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "openbrewery_all";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public BreweryRepository(IHttpClientFactory httpClientFactory, IMemoryCache memoryCache)
    {
        _httpClientFactory = httpClientFactory;
        _cache = memoryCache;
    }

    public async Task<IEnumerable<OpenBreweryDto>> GetAllOpenBreweriesAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out IEnumerable<OpenBreweryDto>? cached) && cached != null)
        {
            return cached;
        }

        // If not cached, fetch from openbrewerydb
        try
        {
            var client = _httpClientFactory.CreateClient("OpenBrewery");
            // We'll pull first 100 results. Adjust per_page as needed.
            // The OpenBrewery API supports pagination. For more complete coverage, implement paging.
            var response = await client.GetAsync("breweries?per_page=100", ct);
            response.EnsureSuccessStatusCode();

            var items = await response.Content.ReadFromJsonAsync<IEnumerable<OpenBreweryDto>>(cancellationToken: ct)
                        ?? Enumerable.Empty<OpenBreweryDto>();

            // store in cache for 10 minutes
            _cache.Set(CacheKey, items, CacheDuration);

            return items;
        }
        catch (Exception)
        {
            // On failure, try return whatever is in cache (stale) or empty
            if (_cache.TryGetValue(CacheKey, out IEnumerable<OpenBreweryDto>? stale) && stale != null)
                return stale;

            return Enumerable.Empty<OpenBreweryDto>();
        }
    }
}
