using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// Ukládání nastavení časovače do souboru timer.json
public static class TimerStorage
{
    // Cesta k souboru, nastavuje se při spuštění aplikace v MauiProgram.cs
    public static string FilePath { get; set; } = "timer.json";

    // Nastavení je jen jedno. Ukládáme ho jako seznam s jednou položkou,
    // abychom mohli použít stejné bezpečné ukládání (JsonFile) jako u hráčů.
    public static TimerSettings Load()
    {
        List<TimerSettings>? items = JsonFile.LoadList<TimerSettings>(FilePath);
        if (items == null || items.Count == 0)
            return new TimerSettings();

        return items[0];
    }

    public static void Save(TimerSettings settings)
    {
        JsonFile.SaveList(FilePath, new List<TimerSettings> { settings });
    }
}
