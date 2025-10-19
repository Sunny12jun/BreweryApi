using BreweryApi.Models;
using BreweryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BreweryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BreweriesController : ControllerBase
{
    private readonly IBreweryService _breweryService;
    private readonly ILogger<BreweriesController> _logger;

    public BreweriesController(IBreweryService breweryService, ILogger<BreweriesController> logger)
    {
        _breweryService = breweryService;
        _logger = logger;
    }

    /// <summary>
    /// Get breweries mapped to generic model.
    /// Query params:
    ///  - search: text search on name and city
    ///  - sortBy: name | city | distance
    ///  - sortOrder: asc | desc
    ///  - latitude, longitude: used for distance calculation & sorting by distance
    ///  - page, pageSize: pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromQuery] BreweryFilterDto filter)
    {
        try
        {

            var breweries = await _breweryService.GetBreweriesAsync(filter);

            return Ok(breweries);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Request cancelled.");
            return StatusCode(499); // Client closed request (non-standard)
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching breweries.");
            return StatusCode(500, new { message = "An error occurred while fetching breweries. See logs for details." });
        }
        }
}
