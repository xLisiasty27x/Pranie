using Pranie.Services;
using Pranie.ViewModels;

namespace Pranie;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<PogodaSerwis>();
        builder.Services.AddSingleton<PogodaViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<CoToZnaczyPage>();

        return builder.Build();
    }
}