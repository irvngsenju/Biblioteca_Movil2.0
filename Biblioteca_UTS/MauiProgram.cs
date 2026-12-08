using Microsoft.Extensions.Logging;
using Biblioteca_UTS.Services;
using Biblioteca_UTS.ViewModels;
using Biblioteca_UTS.Views;

namespace Biblioteca_UTS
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
            // Servicio SQLite (Singleton: una sola instancia en toda la app)
            builder.Services.AddSingleton<DatabaseService>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<CatalogoViewModel>();

            // Vistas
            builder.Services.AddTransient<Inicio_Sesion>();
            builder.Services.AddTransient<Catalogo>();

            return builder.Build();

        }
    }
}
