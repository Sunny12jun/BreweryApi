using System.Net.Http.Json;
using BreweryApi.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace BreweryApi.Services
{
    /// <summary>
    /// Service to retrieve brewery data from the Open Brewery DB API.
    /// </summary>
    public class BreweryService : IBreweryService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BreweryService> _logger;
        private readonly string _baseUrl;

        private const string CacheKeyPrefix = "BREWERIES_CACHE_";

        /// <summary>
        /// Initializes a new instance of <see cref="BreweryService"/>.
        /// </summary>
        /// <param name="httpClientFactory">Factory for creating named HttpClient.</param>
        /// <param name="cache">Memory cache instance.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="settings">External API settings (from appsettings.json).</param>
        public BreweryService(
            IHttpClientFactory httpClientFactory,
            IMemoryCache cache,
            ILogger<BreweryService> logger,
            IOptions<ExternalApiSettings> settings)
        {
            _httpClient = httpClientFactory.CreateClient("OpenBrewery");
            _cache = cache;
            _logger = logger;
            _baseUrl = settings.Value.OpenBreweryApiBaseUrl.TrimEnd('/');
        }

        /// <inheritdoc />
        public async Task<IEnumerable<BreweryDto>> GetBreweriesAsync(BreweryFilterDto filter)
        {
            if (filter == null)
                filter = new BreweryFilterDto();

            // Create a unique cache key based on filter parameters
            string cacheKey = CacheKeyPrefix + System.Text.Json.JsonSerializer.Serialize(filter);

            if (_cache.TryGetValue(cacheKey, out IEnumerable<BreweryDto> cachedResult))
            {
                _logger.LogInformation("Returning breweries from cache.");
                return cachedResult;
            }

            var requestUrl = BuildRequestUrl(filter);

            try
            {
                var breweries = await _httpClient.GetFromJsonAsync<List<OpenBreweryDto>>(requestUrl);

                if (breweries == null || breweries.Count == 0)
                    return Enumerable.Empty<BreweryDto>();

                var result = breweries.Select(b => new BreweryDto
                {
                    Name = b.Name?.Trim(),
                    City = b.City?.Trim(),
                    Phone = b.Phone?.Trim()
                });

                result = filter.SortBy?.Trim().ToLower() switch
                {
                    "name" => result.OrderBy(b => b.Name),
                    "city" => result.OrderBy(b => b.City),
                    "phone" => result.OrderBy(b => b.Phone),
                    _ => result
                };

                // Cache result for 10 minutes
                _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed while fetching breweries.");
                throw new Exception("Failed to retrieve brewery data from the source API.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while fetching breweries.");
                throw new Exception("An unexpected error occurred while fetching brewery data.", ex);
            }
        }

        /// <summary>
        /// Builds the request URL dynamically based on provided filter.
        /// </summary>
        /// <param name="filter">The filter object containing optional query parameters.</param>
        /// <returns>The full request URL.</returns>
        private string BuildRequestUrl(BreweryFilterDto filter)
        {
            var queryParams = new List<string>();

            if (filter.PerPage > 0)
                queryParams.Add($"per_page={filter.PerPage}");

            if (filter.Page > 0)
                queryParams.Add($"page={filter.Page}");

            if (!string.IsNullOrWhiteSpace(filter.Name))
                queryParams.Add($"by_name={Uri.EscapeDataString(filter.Name)}");

            if (!string.IsNullOrWhiteSpace(filter.City))
                queryParams.Add($"by_city={Uri.EscapeDataString(filter.City)}");

            if (!string.IsNullOrWhiteSpace(filter.State))
                queryParams.Add($"by_state={Uri.EscapeDataString(filter.State)}");

            if (!string.IsNullOrWhiteSpace(filter.PostalCode))
                queryParams.Add($"by_postal={Uri.EscapeDataString(filter.PostalCode)}");

            if (!string.IsNullOrWhiteSpace(filter.Country))
                queryParams.Add($"by_country={Uri.EscapeDataString(filter.Country)}");

            if (!string.IsNullOrWhiteSpace(filter.Type))
                queryParams.Add($"by_type={Uri.EscapeDataString(filter.Type)}");

            var queryString = queryParams.Count > 0
                ? $"?{string.Join("&", queryParams)}"
                : string.Empty;

            return $"{_baseUrl}/breweries{queryString}";
        }
    }
}
