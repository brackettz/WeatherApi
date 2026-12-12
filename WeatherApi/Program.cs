using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using WeatherApi.Data;
using WeatherApi.Data.Entities;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddDbContext<WeatherDb>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Weather")));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<WeatherDb>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WeatherDb>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/healthz/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/healthz/ready");

app.MapGet("/load", () =>
{
    long x = 0;
    for (var i = 0; i < 50_000_000; i++) x += i;
    return x;
});

app.MapGet("/forecasts", async (WeatherDb db) =>
    await db.Forecasts.ToListAsync());

app.MapPost("/forecasts", async (Forecast f, WeatherDb db) =>
{
    db.Forecasts.Add(f);
    await db.SaveChangesAsync();
    return Results.Created($"/forecasts/{f.Id}", f);
});
app.Run();