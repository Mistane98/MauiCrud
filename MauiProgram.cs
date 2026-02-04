using Microsoft.Extensions.Logging;
using CRUD.Data;
using CRUD.ViewModels;
using CRUDApp.Views;

namespace CRUD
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

            // ✅ Configuration SQLite
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "eleves.db3"
            );

            builder.Services.AddSingleton(new AppDatabase(dbPath));
            builder.Services.AddSingleton<EleveViewModel>();
            builder.Services.AddSingleton<ElevePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
