using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

var activitySourceName = "aspireManySpans.ApiService";
var activitySource = new ActivitySource(activitySourceName);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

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

string[] summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

async Task SimulateWorkAsync(int index, int millisecondsDelay = 2)
{
    using var activity = activitySource.StartActivity($"WorkIteration{index + 1}");
    // Simulate some work in each iteration.
    await Task.Delay(millisecondsDelay);
}

app.MapGet("/here", async (HttpContext context) =>
{
    // Start activity as before.
    using var activity = activitySource.StartActivity("HereActivity");

    // Prepare response for simple streaming text.
    context.Response.Headers["Content-Type"] = "text/plain; charset=utf-8";
    context.Response.Headers["Cache-Control"] = "no-cache";

    // Try to disable buffering if the server/proxy supports it.
    context.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpResponseBodyFeature>()?.DisableBuffering();

    for (int i = 0; i < 10000; i++)
    {
        await SimulateWorkAsync(i);

        // Every 100 iterations, write a progress chunk and flush so the client receives it incrementally.
        if ((i + 1) % 100 == 0)
        {
            var msg = $"Progress: completed {i + 1} iterations\n";
            await context.Response.WriteAsync(msg);
            await context.Response.Body.FlushAsync();
        }
    }

    // Final message
    await context.Response.WriteAsync("Done\n");
    await context.Response.Body.FlushAsync();
});

app.MapDefaultEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
