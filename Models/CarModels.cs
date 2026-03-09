using System.Text.Json.Serialization;

namespace TestWebAPI.Models;

// ─────────────────────────────────────────────────────────────────────────────
// NHTSA raw response DTOs (used for deserialization from external API)
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Generic NHTSA API envelope — all NHTSA responses share this shape.</summary>
public class NhtsaResponse<T>
{
    [JsonPropertyName("Count")]
    public int Count { get; set; }

    [JsonPropertyName("Message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("SearchCriteria")]
    public string? SearchCriteria { get; set; }

    [JsonPropertyName("Results")]
    public List<T> Results { get; set; } = new();
}

/// <summary>Raw NHTSA make object.</summary>
public class NhtsaMake
{
    [JsonPropertyName("Make_ID")]
    public int MakeId { get; set; }

    [JsonPropertyName("Make_Name")]
    public string MakeName { get; set; } = string.Empty;
}

/// <summary>Raw NHTSA model object (returned by getmodelsformake).</summary>
public class NhtsaModel
{
    [JsonPropertyName("Make_ID")]
    public int MakeId { get; set; }

    [JsonPropertyName("Make_Name")]
    public string MakeName { get; set; } = string.Empty;

    [JsonPropertyName("Model_ID")]
    public int ModelId { get; set; }

    [JsonPropertyName("Model_Name")]
    public string ModelName { get; set; } = string.Empty;
}

/// <summary>Raw NHTSA model-year object (returned by getmodelsformakeyear).</summary>
public class NhtsaModelYear
{
    [JsonPropertyName("Make_ID")]
    public int MakeId { get; set; }

    [JsonPropertyName("Make_Name")]
    public string MakeName { get; set; } = string.Empty;

    [JsonPropertyName("Model_ID")]
    public int ModelId { get; set; }

    [JsonPropertyName("Model_Name")]
    public string ModelName { get; set; } = string.Empty;

    [JsonPropertyName("VehicleTypeId")]
    public int? VehicleTypeId { get; set; }

    [JsonPropertyName("VehicleTypeName")]
    public string? VehicleTypeName { get; set; }
}

// ─────────────────────────────────────────────────────────────────────────────
// Our clean API response DTOs (returned to callers of this API)
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Represents a single car make.</summary>
public class CarMakeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>Represents a single car model.</summary>
public class CarModelDto
{
    public int MakeId { get; set; }
    public string MakeName { get; set; } = string.Empty;
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
}

/// <summary>Represents a year in which a specific make+model was produced.</summary>
public class CarYearDto
{
    public int Year { get; set; }
    public string MakeName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
}

/// <summary>Standard envelope wrapping all list responses from this API.</summary>
public class ApiResponse<T>
{
    public int Count { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? SearchCriteria { get; set; }
    public List<T> Results { get; set; } = new();
}
