using System.Text.Json.Serialization;

namespace Pranie.Models;

public class PogodaOdpowiedz
{
    [JsonPropertyName("current")]
    public WarunkiTeraz? Current { get; set; }

    [JsonPropertyName("hourly")]
    public PrognozaGodzinowa? Hourly { get; set; }
}