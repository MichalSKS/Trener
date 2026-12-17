using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// Ukládání a načítání zápasů ze souboru matches.json (funguje stejně jako TrainingStorage)
public static class MatchStorage
{
    // Cesta k souboru, nastavuje se při spuštění aplikace v MauiProgram.cs
    public static string FilePath { get; set; } = "matches.json";

    public static List<Match> LoadMatches()
    {
        List<Match>? matches = JsonFile.LoadList<Match>(FilePath);

        // Při prvním spuštění vytvoříme testovací zápas se sestavou.
        // Sestava potřebuje Id hráčů, proto nejdřív načteme soupisku.
        if (matches == null)
        {
            matches = SampleData.CreateMatches(PlayerStorage.LoadPlayers());
            SaveMatches(matches);
        }

        // Nejnovější zápas bude nahoře
        return matches.OrderByDescending(m => m.Date).ThenByDescending(m => m.StartTime).ToList();
    }

    public static void SaveMatches(List<Match> matches)
    {
        JsonFile.SaveList(FilePath, matches);
    }
}
