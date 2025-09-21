using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using AreaRectanguloApp.ViewModels;
using AreaRectanguloApp.Views;

namespace AreaRectanguloApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Registrar el ViewModel y la Página si lo deseas para inyección de dependencias
            builder.Services.AddTransient<AreaRectanguloViewModel>();
            builder.Services.AddTransient<AreaRectanguloPage>();

            return builder.Build();
        }
    }
}
