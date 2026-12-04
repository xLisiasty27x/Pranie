using System.Text.Json.Serialization;

namespace Pranie.Models;

public class PogodaOdpowiedz
{
    [JsonPropertyName("current")]
    public WarunkiTeraz? Current { get; set; }
}