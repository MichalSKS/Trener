using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Když se při načítání dat našel poškozený soubor, ukáže uživateli upozornění.
// Volá se v OnAppearing obrazovek, které načítají data.
public static class StorageWarning
{
    public static async void ShowIfAny(Page page)
    {
        if (JsonFile.LastWarning == null)
            return;

        string message = JsonFile.LastWarning;
        JsonFile.LastWarning = null;   // upozornění ukážeme jen jednou

        await page.DisplayAlertAsync("Problém s daty", message, "OK");
    }
}
