using Pranie.ViewModels;

namespace Pranie;

public partial class MainPage : ContentPage
{
    private readonly PogodaViewModel viewModel;
    private bool czyZaladowanoNaStarcie;

    public MainPage(PogodaViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = this.viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!czyZaladowanoNaStarcie)
        {
            czyZaladowanoNaStarcie = true;
            await viewModel.Odswiez();
        }
    }

    private async void OnCoToZnaczyClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CoToZnaczyPage));
    }
}