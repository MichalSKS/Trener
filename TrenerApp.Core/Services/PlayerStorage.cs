using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// Ukládání a načítání hráčů ze souboru players.json
public static class PlayerStorage
{
    // Cesta k souboru, nastavuje se při spuštění aplikace v MauiProgram.cs
    public static string FilePath { get; set; } = "players.json";

    // Načte všechny hráče ze souboru
    public static List<Player> LoadPlayers()
    {
        // JsonFile vrátí null jen tehdy, když soubor ještě neexistuje.
        // Poškozený soubor ošetří sám (záloha / prázdný seznam), aplikace nespadne.
        List<Player>? players = JsonFile.LoadList<Player>(FilePath);

        // Při prvním spuštění soubor neexistuje -> vytvoříme ho z testovacích dat
        if (players == null)
        {
            players = SampleData.CreatePlayers();
            SavePlayers(players);
        }

        // Seřadíme podle čísla dresu
        return players.OrderBy(p => p.JerseyNumber).ToList();
    }

    // Uloží celý seznam hráčů do souboru (bezpečně přes dočasný soubor)
    public static void SavePlayers(List<Player> players)
    {
        JsonFile.SaveList(FilePath, players);
    }
}
