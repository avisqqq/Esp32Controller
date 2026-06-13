using System.Text.Json.Serialization;


namespace Esp32Collector;

public sealed class SensorResponse
{

    [JsonPropertyName("temperature_c")]
    public double TemperatureC { get; set; }

    [JsonPropertyName("humidity")]
    public double Humidity { get; set; }
}
