
using System.ComponentModel;
using Pranie.Services;

namespace Pranie.ViewModels;

public class PogodaViewModel : INotifyPropertyChanged
{
    private readonly PogodaSerwis serwis = new();

    public string Temperatura { get; set; } = "Ładowanie...";
    public string Opady { get; set; } = "Ładowanie...";
    public string Wiatr { get; set; } = "Ładowanie...";

    public bool IsBusy { get; set; }

    public Command OdswiezCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public PogodaViewModel()
    {
        OdswiezCommand = new Command(
            async () => await Odswiez(),
            () => !IsBusy
        );
    }

    public async Task Odswiez()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
        OdswiezCommand.ChangeCanExecute();

        try
        {
            var dane = await serwis.PobierzAsync();

            Temperatura = dane?.Current?.Temperature + " °C";
            Opady = dane?.Current?.Precipitation + " mm";
            Wiatr = dane?.Current?.WindSpeed + " km/h";

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Temperatura)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Opady)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Wiatr)));
        }
        finally
        {
            IsBusy = false;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
            OdswiezCommand.ChangeCanExecute();
        }
    }
}
