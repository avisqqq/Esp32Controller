namespace Esp32Collector;

public sealed class SensorReading
{

    public long Id { get; set; }

    public double TemperatureC { get; set; }

    public double Humidity { get; set; }


    public DateTime RecordAtUtc { get; set; }


}
