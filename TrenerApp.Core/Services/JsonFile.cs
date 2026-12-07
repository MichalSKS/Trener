using System.Text.Json;

namespace TrenerApp.Core.Services;

// Bezpečné čtení a zápis seznamů do JSON souborů.
// Používá ho PlayerStorage i TrainingStorage, aby se kód neopakoval.
public static class JsonFile
{
    // Když se při načítání něco pokazí, uloží se sem zpráva pro uživatele.
    // Obrazovka si ji přečte, ukáže upozornění a nastaví ji zpět na null.
    public static string? LastWarning { get; set; }

    // Uloží seznam do souboru ATOMICKY:
    // 1. zapíše data do dočasného souboru players.json.tmp,
    // 2. starou (fungující) verzi zkopíruje do zálohy players.json.bak,
    // 3. dočasný soubor přejmenuje na players.json.
    // Když aplikace spadne nebo se vybije telefon uprostřed zápisu,
    // poškodí se jen .tmp soubor a původní data zůstanou celá.
    public static void SaveList<T>(string path, List<T> items)
    {
        string json = JsonSerializer.Serialize(items, JsonSettings.Options);
        string tmpPath = path + ".tmp";
        string backupPath = path + ".bak";

        File.WriteAllText(tmpPath, json);

        if (File.Exists(path))
            File.Copy(path, backupPath, true);

        // Přejmenování souboru je jedna operace souborového systému,
        // takže soubor je vždy buď celý starý, nebo celý nový.
        File.Move(tmpPath, path, true);
    }

    // Načte seznam ze souboru.
    // Vrátí null jen tehdy, když soubor vůbec neexistuje (první spuštění).
    // Když je soubor poškozený, zkusí zálohu .bak; když nejde ani ta, vrátí prázdný seznam.
    public static List<T>? LoadList<T>(string path)
    {
        if (!File.Exists(path))
            return null;

        List<T>? items = TryRead<T>(path);
        if (items != null)
            return items;

        // Hlavní soubor nejde přečíst -> odsuneme ho stranou, aby se nepřepsal
        // a dal se případně opravit ručně (např. players.json.poskozeny-20261208-101500)
        string brokenPath = path + ".poskozeny-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        File.Move(path, brokenPath, true);

        // Zkusíme zálohu z posledního úspěšného uložení
        string backupPath = path + ".bak";
        List<T>? backup = File.Exists(backupPath) ? TryRead<T>(backupPath) : null;
        if (backup != null)
        {
            File.Copy(backupPath, path, true);
            LastWarning = "Soubor s daty byl poškozený. Data byla obnovena ze zálohy.";
            return backup;
        }

        // Nejde ani záloha -> začneme s prázdným seznamem.
        // Prázdný soubor hned uložíme, aby se při dalším spuštění
        // nevytvořila znovu testovací data.
        List<T> empty = new List<T>();
        SaveList(path, empty);
        LastWarning = "Soubor s daty byl poškozený a nepodařilo se ho obnovit. "
                    + "Původní soubor je uložený jako " + Path.GetFileName(brokenPath) + ".";
        return empty;
    }

    // Pokusí se soubor přečíst. Při jakékoli chybě (poškozený JSON,
    // soubor nejde otevřít...) vrátí null místo pádu aplikace.
    private static List<T>? TryRead<T>(string path)
    {
        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json, JsonSettings.Options);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}
