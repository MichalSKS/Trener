using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// Ukládání a načítání tréninků ze souboru trainings.json (funguje stejně jako PlayerStorage)
public static class TrainingStorage
{
    // Cesta k souboru, nastavuje se při spuštění aplikace v MauiProgram.cs
    public static string FilePath { get; set; } = "trainings.json";

    public static List<Training> LoadTrainings()
    {
        List<Training>? trainings = JsonFile.LoadList<Training>(FilePath);

        // Při prvním spuštění vytvoříme 3 testovací tréninky.
        // Docházka potřebuje Id hráčů, proto nejdřív načteme soupisku.
        if (trainings == null)
        {
            List<Player> players = PlayerStorage.LoadPlayers();
            trainings = SampleData.CreateTrainings(players);
            SaveTrainings(trainings);
        }

        // Nejnovější trénink bude nahoře
        return trainings.OrderByDescending(t => t.Date).ThenByDescending(t => t.StartTime).ToList();
    }

    public static void SaveTrainings(List<Training> trainings)
    {
        JsonFile.SaveList(FilePath, trainings);
    }
}
