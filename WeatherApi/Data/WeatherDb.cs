using Microsoft.EntityFrameworkCore;
using WeatherApi.Data.Entities;

namespace WeatherApi.Data;

public class WeatherDb(DbContextOptions<WeatherDb> options) : DbContext(options)
{
    public DbSet<Forecast> Forecasts => Set<Forecast>();
}
