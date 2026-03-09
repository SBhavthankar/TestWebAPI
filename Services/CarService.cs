using System.Text.Json;
using TestWebAPI.Models;

namespace TestWebAPI.Services;

public class CarService : ICarService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CarService> _logger;

    // Scan years from this value up to the current year for the years endpoint
    private const int YearRangeStart = 2000;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CarService(HttpClient httpClient, ILogger<CarService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ApiResponse<CarMakeDto>> GetAllMakesAsync()
    {
        _logger.LogInformation("Fetching all makes from NHTSA");

        var nhtsaResponse = await FetchAsync<NhtsaMake>("vehicles/getallmakes?format=json");

        var results = nhtsaResponse.Results
            .Select(m => new CarMakeDto { Id = m.MakeId, Name = m.MakeName })
            .OrderBy(m => m.Name)
            .ToList();

        return new ApiResponse<CarMakeDto>
        {
            Count = results.Count,
            Message = nhtsaResponse.Message,
            SearchCriteria = nhtsaResponse.SearchCriteria,
            Results = results
        };
    }

    public async Task<ApiResponse<CarModelDto>> GetModelsForMakeAsync(string make)
    {
        _logger.LogInformation("Fetching models for make: {Make}", make);

        var url = $"vehicles/getmodelsformake/{Uri.EscapeDataString(make)}?format=json";
        var nhtsaResponse = await FetchAsync<NhtsaModel>(url);

        var results = nhtsaResponse.Results
            .Select(m => new CarModelDto
            {
                MakeId    = m.MakeId,
                MakeName  = m.MakeName,
                ModelId   = m.ModelId,
                ModelName = m.ModelName
            })
            .OrderBy(m => m.ModelName)
            .ToList();

        return new ApiResponse<CarModelDto>
        {
            Count = results.Count,
            Message = nhtsaResponse.Message,
            SearchCriteria = nhtsaResponse.SearchCriteria,
            Results = results
        };
    }

    public async Task<ApiResponse<CarYearDto>> GetYearsForMakeModelAsync(string make, string model)
    {
        _logger.LogInformation("Fetching model years for make: {Make}, model: {Model}", make, model);

        int currentYear = DateTime.UtcNow.Year;

        // Fan out one request per year in parallel
        var yearTasks = Enumerable
            .Range(YearRangeStart, currentYear - YearRangeStart + 1)
            .Select(year => FetchYearAsync(make, year))
            .ToList();

        var allYearResults = await Task.WhenAll(yearTasks);

        // Keep only years where the model was found (case-insensitive)
        var matched = allYearResults
            .Where(r => r.results.Any(item =>
                string.Equals(item.ModelName, model, StringComparison.OrdinalIgnoreCase)))
            .Select(r => new CarYearDto
            {
                Year      = r.year,
                MakeName  = make,
                ModelName = model
            })
            .OrderBy(r => r.Year)
            .ToList();

        return new ApiResponse<CarYearDto>
        {
            Count          = matched.Count,
            Message        = matched.Count > 0
                                 ? "Results returned successfully"
                                 : $"No results found for {make} {model}",
            SearchCriteria = $"Make:{make} | Model:{model}",
            Results        = matched
        };
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task<NhtsaResponse<T>> FetchAsync<T>(string relativeUrl)
    {
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(relativeUrl);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling NHTSA: {Url}", relativeUrl);
            throw;
        }

        var content = await response.Content.ReadAsStringAsync();

        try
        {
            var result = JsonSerializer.Deserialize<NhtsaResponse<T>>(content, JsonOptions);
            return result ?? throw new InvalidOperationException("Deserialization returned null.");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize NHTSA response from {Url}", relativeUrl);
            throw;
        }
    }

    private async Task<(int year, List<NhtsaModelYear> results)> FetchYearAsync(string make, int year)
    {
        var url = $"vehicles/getmodelsformakeyear/make/{Uri.EscapeDataString(make)}/modelyear/{year}?format=json";
        try
        {
            var nhtsaResponse = await FetchAsync<NhtsaModelYear>(url);
            return (year, nhtsaResponse.Results);
        }
        catch (Exception ex)
        {
            // A single year failing should not abort the entire fan-out
            _logger.LogWarning(ex, "Could not fetch year {Year} for make {Make}", year, make);
            return (year, new List<NhtsaModelYear>());
        }
    }
}
