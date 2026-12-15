using System.Text.Json.Serialization;

namespace Pranie.Models;

public class PrognozaGodzinowa
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public List<double>? Temperature { get; set; }

    [JsonPropertyName("precipitation")]
    public List<double>? Precipitation { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public List<double>? WindSpeed { get; set; }
}