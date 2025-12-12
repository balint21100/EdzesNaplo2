using Microcharts.Maui;
using Microsoft.Extensions.Logging;

namespace EdzesNaplo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMicrocharts()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainPageViewModel>();

            builder.Services.AddSingleton<SQLITEDatabase>();

            builder.Services.AddSingleton<AppShell>();

            builder.Services.AddTransient<AddPage>();
            builder.Services.AddTransient<AddPageViewModel>();

            builder.Services.AddTransient<StatPage>();
            builder.Services.AddTransient<StatPageViewModel>();

            return builder.Build();
        }
    }
}
