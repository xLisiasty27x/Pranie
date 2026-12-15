using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Pranie.Models;
using Pranie.Services;

namespace Pranie.ViewModels;

public class PogodaViewModel : INotifyPropertyChanged
{
    private readonly PogodaSerwis serwis;

    private string temperatura = "Oczekiwanie na dane...";
    private string opady = "Oczekiwanie na dane...";
    private string wiatr = "Oczekiwanie na dane...";
    private string ostatniaAktualizacja = "Brak danych";
    private string komunikatBledu = string.Empty;
    private string krotkaRada = "Pobierz dane, aby sprawdzić warunki do suszenia.";
    private string ocenaTemperatury = "Brak danych do porównania z progami.";
    private string ocenaOpadow = "Brak danych do porównania z progami.";
    private string ocenaWiatru = "Brak danych do porównania z progami.";
    private string praktycznaRada = "Odśwież pogodę na ekranie głównym, aby zobaczyć indywidualną poradę.";
    private bool isBusy;

    public string Temperatura
    {
        get => temperatura;
        set => Ustaw(ref temperatura, value);
    }

    public string Opady
    {
        get => opady;
        set => Ustaw(ref opady, value);
    }

    public string Wiatr
    {
        get => wiatr;
        set => Ustaw(ref wiatr, value);
    }

    public string OstatniaAktualizacja
    {
        get => ostatniaAktualizacja;
        set => Ustaw(ref ostatniaAktualizacja, value);
    }

    public string KomunikatBledu
    {
        get => komunikatBledu;
        set
        {
            if (Ustaw(ref komunikatBledu, value))
                OnPropertyChanged(nameof(CzyJestBlad));
        }
    }

    public bool CzyJestBlad => !string.IsNullOrWhiteSpace(KomunikatBledu);

    public string KrotkaRada
    {
        get => krotkaRada;
        set => Ustaw(ref krotkaRada, value);
    }

    public string OcenaTemperatury
    {
        get => ocenaTemperatury;
        set => Ustaw(ref ocenaTemperatury, value);
    }

    public string OcenaOpadow
    {
        get => ocenaOpadow;
        set => Ustaw(ref ocenaOpadow, value);
    }

    public string OcenaWiatru
    {
        get => ocenaWiatru;
        set => Ustaw(ref ocenaWiatru, value);
    }

    public string PraktycznaRada
    {
        get => praktycznaRada;
        set => Ustaw(ref praktycznaRada, value);
    }

    public bool IsBusy
    {
        get => isBusy;
        set
        {
            if (Ustaw(ref isBusy, value))
                OdswiezCommand.ChangeCanExecute();
        }
    }

    public ObservableCollection<GodzinaPrognozy> PrognozaGodzinowa { get; } = new();

    public Command OdswiezCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public PogodaViewModel(PogodaSerwis serwis)
    {
        this.serwis = serwis;

        OdswiezCommand = new Command(
            async () => await Odswiez(),
            () => !IsBusy
        );
    }

    public async Task Odswiez()
    {
        if (IsBusy)
            return;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            KomunikatBledu = "Brak dostępu do internetu. Sprawdź Wi-Fi lub dane komórkowe i kliknij „Odśwież”.";
            return;
        }

        IsBusy = true;
        KomunikatBledu = string.Empty;

        try
        {
            var dane = await serwis.PobierzAsync();

            if (dane?.Current is null)
            {
                KomunikatBledu = "Serwer zwrócił puste dane pogodowe. Spróbuj ponownie za chwilę.";
                return;
            }

            double? temp = dane.Current.Temperature;
            double? deszcz = dane.Current.Precipitation;
            double? predkoscWiatru = dane.Current.WindSpeed;

            Temperatura = temp.HasValue ? $"{temp.Value:0.0} °C" : "Brak danych";
            Opady = deszcz.HasValue ? $"{deszcz.Value:0.0} mm" : "Brak danych";
            Wiatr = predkoscWiatru.HasValue ? $"{predkoscWiatru.Value:0.0} km/h" : "Brak danych";
            OstatniaAktualizacja = $"Zaktualizowano: {DateTime.Now:HH:mm:ss}";

            AktualizujInterpretacje(temp, deszcz, predkoscWiatru);
            UzupelnijPrognozeGodzinowa(dane.Hourly);
        }
        catch (HttpRequestException)
        {
            KomunikatBledu = "Nie udało się połączyć z serwerem pogodowym Open-Meteo. Sprawdź sieć i spróbuj ponownie.";
        }
        catch (TaskCanceledException)
        {
            KomunikatBledu = "Przekroczono czas oczekiwania na odpowiedź serwera (10 s). Spróbuj odświeżyć za chwilę.";
        }
        catch (Exception)
        {
            KomunikatBledu = "Wystąpił nieoczekiwany błąd podczas pobierania danych. Kliknij „Odśwież”, aby spróbować ponownie.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AktualizujInterpretacje(double? temp, double? deszcz, double? predkoscWiatru)
    {
        OcenaTemperatury = temp switch
        {
            null => "Brak odczytu temperatury.",
            >= 15 => "Dobrze (≥ 15 °C) – ciepło, pranie wyschnie szybko.",
            >= 5 => "Średnio (5–14,9 °C) – chłodniej, pranie będzie schło dłużej.",
            > 0 => "Słabo (0,1–4,9 °C) – zimno, pranie będzie schło bardzo wolno.",
            _ => "Mróz (≤ 0 °C) – pranie zamarznie na sztywno."
        };

        OcenaOpadow = deszcz switch
        {
            null => "Brak odczytu opadów.",
            <= 0 => "Dobrze (0 mm) – brak opadów, nie zmoknie.",
            _ => "Źle (> 0 mm) – występują opady deszczu lub śniegu."
        };

        OcenaWiatru = predkoscWiatru switch
        {
            null => "Brak odczytu wiatru.",
            >= 5 and <= 25 => "Dobrze (5–25 km/h) – umiarkowany wiatr przyspiesza schnięcie.",
            < 5 => "Średnio (< 5 km/h) – bardzo słaby wiatr, wilgoć odparowuje wolniej.",
            _ => "Uwaga (> 25 km/h) – silny wiatr może zrzucić pranie z suszarki."
        };

        if ((deszcz ?? 0) > 0)
        {
            KrotkaRada = "Nie susz na zewnątrz – występują opady.";
            PraktycznaRada = "Dzisiaj lepiej rozstawić suszarkę w mieszkaniu. Aktualnie występują opady, więc pranie na balkonie lub w ogrodzie zmoknie.";
        }
        else if ((temp ?? 0) <= 0)
        {
            KrotkaRada = "Mróz – nie wystawiaj prania, zamarznie.";
            PraktycznaRada = "Temperatura wynosi 0 °C lub mniej. Mokre ubrania na zewnątrz szybko zamarzną i zesztywnieją – najlepiej suszyć je w domu. (Na suchym mrozie woda może powoli odparować przez sublimację, ale trwa to długo i pranie i tak trzeba dosuszyć w cieple).";
        }
        else if ((temp ?? 0) < 5)
        {
            KrotkaRada = "Lepiej suszyć w domu – jest zbyt zimno.";
            PraktycznaRada = "Temperatura jest poniżej 5 °C. Pranie na zewnątrz będzie schło bardzo wolno – wygodniej i szybciej wysuszysz je w ciepłym pomieszczeniu.";
        }
        else if ((predkoscWiatru ?? 0) > 25)
        {
            KrotkaRada = "Uwaga na silny wiatr – dobrze przypnij pranie.";
            PraktycznaRada = "Nie pada, ale wiatr przekracza 25 km/h. Jeśli wystawiasz pranie na zewnątrz, użyj mocnych klamerek i ustaw suszarkę w osłoniętym miejscu.";
        }
        else if ((temp ?? 0) >= 15 && (predkoscWiatru ?? 0) >= 5)
        {
            KrotkaRada = "Świetne warunki do suszenia prania na zewnątrz!";
            PraktycznaRada = "Brak opadów, przyjemna temperatura i dobry ruch powietrza. Możesz śmiało rozwiesić pranie na zewnątrz – wyschnie sprawnie.";
        }
        else
        {
            KrotkaRada = "Umiarkowane warunki – pranie wyschnie, ale wolniej.";
            PraktycznaRada = "Nie pada, więc możesz wystawić pranie na zewnątrz, ale ze względu na niższą temperaturę lub słaby wiatr zaplanuj na suszenie więcej czasu (albo dosusz je w domu).";
        }
    }

    private void UzupelnijPrognozeGodzinowa(PrognozaGodzinowa? hourly)
    {
        PrognozaGodzinowa.Clear();

        if (hourly?.Time is null || hourly.Temperature is null ||
            hourly.Precipitation is null || hourly.WindSpeed is null)
        {
            return;
        }

        int liczba = new[]
        {
            hourly.Time.Count,
            hourly.Temperature.Count,
            hourly.Precipitation.Count,
            hourly.WindSpeed.Count
        }.Min();

        DateTime teraz = DateTime.Now;
        var odTeraz = new List<GodzinaPrognozy>();
        var wszystkie = new List<GodzinaPrognozy>();

        for (int i = 0; i < liczba; i++)
        {
            double t = hourly.Temperature[i];
            double p = hourly.Precipitation[i];
            double w = hourly.WindSpeed[i];

            string godzinaTekst = hourly.Time[i];
            bool sparsowano = DateTime.TryParse(hourly.Time[i], out DateTime dataGodzina);
            if (sparsowano)
                godzinaTekst = dataGodzina.ToString("HH:mm");

            var element = new GodzinaPrognozy
            {
                Godzina = godzinaTekst,
                TemperaturaTekst = $"{t:0.0} °C",
                OpadyTekst = $"Opady: {p:0.0} mm",
                WiatrTekst = $"Wiatr: {w:0.0} km/h",
                Ocena = OcenGodzine(t, p, w)
            };

            wszystkie.Add(element);

            if (!sparsowano || dataGodzina >= new DateTime(teraz.Year, teraz.Month, teraz.Day, teraz.Hour, 0, 0))
                odTeraz.Add(element);
        }

        var doWyswietlenia = odTeraz.Count > 0 ? odTeraz : wszystkie;
        foreach (var item in doWyswietlenia)
            PrognozaGodzinowa.Add(item);
    }

    private static string OcenGodzine(double temp, double opady, double wiatr)
    {
        if (opady > 0) return "Nie susz (deszcz)";
        if (temp <= 0) return "Mróz (zamarznie)";
        if (temp < 5) return "Za zimno";
        if (wiatr > 25) return "Silny wiatr";
        if (temp >= 15 && wiatr >= 5) return "Idealnie";
        return "Umiarkowanie";
    }

    private bool Ustaw<T>(ref T pole, T wartosc, [CallerMemberName] string? nazwa = null)
    {
        if (EqualityComparer<T>.Default.Equals(pole, wartosc))
            return false;

        pole = wartosc;
        OnPropertyChanged(nazwa);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? nazwa = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
}