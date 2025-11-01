using ApiService;

using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

//builder.AddRedisClient("val-key");

// Configure Memcached client, which also configures the distributed cache.
builder.Services.AddEnyimMemcached(options =>
{
    var memcachedEndpoint = builder.Configuration["services:val-key:tcp:0"];
    if (!string.IsNullOrEmpty(memcachedEndpoint))
    {
        // Parse endpoint (e.g., "tcp://localhost:11211" -> "localhost:11211")
        var host = memcachedEndpoint.Replace("tcp://", "").Split(":");
        options.AddServer(host[0], int.Parse(host[1])); // Figure out a better way to do this.
    }
});

builder.Services.AddSingleton<ICacheService, DistributedCacheService>();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

string[] summaries =
    ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

app.MapGet("/weatherforecast", async (ICacheService cacheService, ILogger<Program> logger) =>
    {
        var foundInCache = await cacheService.GetAsync<WeatherForecast[]>("weatherforecast");

        if (foundInCache is not null)
        {
            logger.LogInformation("Found weather forecast in cache");
            return foundInCache;
        }

        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();

        await cacheService.SetAsync("weatherforecast", forecast);

        return forecast;
    })
    .WithName("GetWeatherForecast");

app.MapDefaultEndpoints();

app.Run();

namespace ApiService
{
    record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
    {
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
}