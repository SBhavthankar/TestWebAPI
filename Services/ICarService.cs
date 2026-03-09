using TestWebAPI.Models;

namespace TestWebAPI.Services;

public interface ICarService
{
    /// <summary>Returns all vehicle makes from NHTSA.</summary>
    Task<ApiResponse<CarMakeDto>> GetAllMakesAsync();

    /// <summary>Returns all models for a given make name.</summary>
    Task<ApiResponse<CarModelDto>> GetModelsForMakeAsync(string make);

    /// <summary>
    /// Returns the model years (2000 to present) in which the specified
    /// make + model combination was produced.
    /// </summary>
    Task<ApiResponse<CarYearDto>> GetYearsForMakeModelAsync(string make, string model);
}
