using BreweryApi.Models;

namespace BreweryApi.Services;

public interface IBreweryService
{
    Task<IEnumerable<BreweryDto>> GetBreweriesAsync(BreweryFilterDto filter);

}

