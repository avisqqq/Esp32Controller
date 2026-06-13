using Microsoft.EntityFrameworkCore;


namespace Esp32Collector;

public sealed class SensorDbContext(DbContextOptions<SensorDbContext> options) : DbContext(options)
{
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();
}
