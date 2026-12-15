using Pranie.ViewModels;

namespace Pranie;

public partial class CoToZnaczyPage : ContentPage
{
    public CoToZnaczyPage(PogodaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnWrocClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}