using TestWebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title       = "TestWebAPI - Car Data",
        Version     = "v1",
        Description = "A REST API that wraps the free NHTSA Vehicle API " +
                      "(https://vpic.nhtsa.dot.gov/api/). No API key required.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "NHTSA vPIC API",
            Url  = new Uri("https://vpic.nhtsa.dot.gov/api/")
        }
    });

    // Include XML doc comments from controller summaries in Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// ── Typed HttpClient for NHTSA ────────────────────────────────────────────────
builder.Services.AddHttpClient<ICarService, CarService>(client =>
{
    client.BaseAddress = new Uri("https://vpic.nhtsa.dot.gov/api/");
    client.Timeout     = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "TestWebAPI/1.0");
});

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TestWebAPI v1");
    options.RoutePrefix = string.Empty; // Swagger UI served at app root "/"
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
