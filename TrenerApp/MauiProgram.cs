using Microsoft.Extensions.Logging;
using TrenerApp.Core.Services;

namespace TrenerApp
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

            // Soubor s hráči bude ve složce, kam si aplikace smí ukládat data
            PlayerStorage.FilePath = Path.Combine(FileSystem.AppDataDirectory, "players.json");
            TrainingStorage.FilePath = Path.Combine(FileSystem.AppDataDirectory, "trainings.json");
            MatchStorage.FilePath = Path.Combine(FileSystem.AppDataDirectory, "matches.json");
            TimerStorage.FilePath = Path.Combine(FileSystem.AppDataDirectory, "timer.json");

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
