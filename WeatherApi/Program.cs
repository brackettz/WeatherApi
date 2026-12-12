using Microsoft.EntityFrameworkCore;
using WeatherApi.Data;
using WeatherApi.Data.Entities;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddDbContext<WeatherDb>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Weather")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/forecasts", async (WeatherDb db) =>
    await db.Forecasts.ToListAsync());

app.MapPost("/forecasts", async (Forecast f, WeatherDb db) =>
{
    db.Forecasts.Add(f);
    await db.SaveChangesAsync();
    return Results.Created($"/forecasts/{f.Id}", f);
});
app.Run();