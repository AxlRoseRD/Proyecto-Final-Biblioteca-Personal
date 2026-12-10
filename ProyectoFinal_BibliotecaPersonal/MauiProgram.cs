using Microsoft.Extensions.Logging;
using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.Views;
using Microsoft.Extensions.DependencyInjection;
using ProyectoFinal_BibliotecaPersonal.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal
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

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddTransient<BookDetailPage>();
            builder.Services.AddSingleton<BookApiService>();
            builder.Services.AddTransient<BookDetailViewModel>();
            builder.Services.AddTransient<AddBookViewModel>();
            builder.Services.AddTransient<AddBookPage>();
            builder.Services.AddTransient<StatisticsViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
