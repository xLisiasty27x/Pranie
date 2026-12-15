using System.Net.Http.Json;
using Pranie.Models;

namespace Pranie.Services;

public class PogodaSerwis
{
    private readonly HttpClient http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10)
    };

    public async Task<PogodaOdpowiedz?> PobierzAsync()
    {
        string adres = "v1/forecast?latitude=50.06&longitude=19.94" +
                       "&current=temperature_2m,precipitation,wind_speed_10m" +
                       "&hourly=temperature_2m,precipitation,wind_speed_10m" +
                       "&forecast_days=1&timezone=Europe/Warsaw";

        return await http.GetFromJsonAsync<PogodaOdpowiedz>(adres);
    }
}