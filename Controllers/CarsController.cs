using Microsoft.AspNetCore.Mvc;
using TestWebAPI.Models;
using TestWebAPI.Services;

namespace TestWebAPI.Controllers;

/// <summary>
/// Provides endpoints for querying vehicle data sourced from the
/// NHTSA (National Highway Traffic Safety Administration) public API.
/// </summary>
[ApiController]
[Route("api/cars")]
[Produces("application/json")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly ILogger<CarsController> _logger;

    public CarsController(ICarService carService, ILogger<CarsController> logger)
    {
        _carService = carService;
        _logger     = logger;
    }

    /// <summary>Returns all vehicle makes registered with NHTSA.</summary>
    /// <remarks>
    /// Sourced from the NHTSA vPIC API. Results are sorted alphabetically.
    /// Note: NHTSA contains 12,000+ makes including obscure manufacturers.
    /// </remarks>
    /// <response code="200">List of all makes returned successfully.</response>
    /// <response code="502">Could not reach the upstream NHTSA API.</response>
    [HttpGet("makes")]
    [ProducesResponseType(typeof(ApiResponse<CarMakeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetAllMakes()
    {
        try
        {
            var result = await _carService.GetAllMakesAsync();
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Upstream NHTSA API unavailable");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Upstream API unavailable. Please try again later." });
        }
    }

    /// <summary>Returns all models for a given vehicle make.</summary>
    /// <param name="make">
    /// The make name to search for (e.g. "Toyota", "Ford", "BMW").
    /// Case-insensitive. Partial matches are supported by NHTSA.
    /// </param>
    /// <response code="200">List of models returned successfully.</response>
    /// <response code="400">Make parameter is empty or whitespace.</response>
    /// <response code="502">Could not reach the upstream NHTSA API.</response>
    [HttpGet("models/{make}")]
    [ProducesResponseType(typeof(ApiResponse<CarModelDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetModelsForMake(string make)
    {
        if (string.IsNullOrWhiteSpace(make))
            return BadRequest(new { error = "Make parameter cannot be empty." });

        try
        {
            var result = await _carService.GetModelsForMakeAsync(make);
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Upstream NHTSA API unavailable for make: {Make}", make);
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Upstream API unavailable. Please try again later." });
        }
    }

    /// <summary>
    /// Returns the model years (2000 to present) in which a specific
    /// make and model combination was produced.
    /// </summary>
    /// <param name="make">The vehicle make (e.g. "Toyota").</param>
    /// <param name="model">The vehicle model (e.g. "Camry").</param>
    /// <remarks>
    /// Queries NHTSA year-by-year from 2000 to the current year in parallel.
    /// Response may take 1–3 seconds due to the fan-out queries.
    /// Returns an empty results list if the make/model combination is not found.
    /// </remarks>
    /// <response code="200">List of years returned (may be empty if not found).</response>
    /// <response code="400">Make or model parameter is empty or whitespace.</response>
    /// <response code="502">Could not reach the upstream NHTSA API.</response>
    [HttpGet("years/{make}/{model}")]
    [ProducesResponseType(typeof(ApiResponse<CarYearDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetYearsForMakeModel(string make, string model)
    {
        if (string.IsNullOrWhiteSpace(make))
            return BadRequest(new { error = "Make parameter cannot be empty." });

        if (string.IsNullOrWhiteSpace(model))
            return BadRequest(new { error = "Model parameter cannot be empty." });

        try
        {
            var result = await _carService.GetYearsForMakeModelAsync(make, model);
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Upstream NHTSA API unavailable for {Make}/{Model}", make, model);
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Upstream API unavailable. Please try again later." });
        }
    }
}
