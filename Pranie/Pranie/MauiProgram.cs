
using Microsoft.Extensions.Logging;
using Pranie.Services;

namespace Pranie;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<PogodaSerwis>();

        return builder.Build();
    }
}
