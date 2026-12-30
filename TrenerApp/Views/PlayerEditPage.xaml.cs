using System.Globalization;
using TrenerApp.Core.Models;
using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Formulář pro přidání nového hráče nebo úpravu existujícího
public partial class PlayerEditPage : ContentPage
{
    private Player player;   // hráč, kterého upravujeme
    private bool isNew;      // true = přidáváme nového hráče

    // Když přijde null, jde o nového hráče
    public PlayerEditPage(Player? playerToEdit)
    {
        InitializeComponent();

        // Posty v Pickeru jsou ve stejném pořadí jako v enumu PlayerPosition,
        // takže SelectedIndex odpovídá číslu postu (0 = brankář, 1 = obránce...)
        PositionPicker.ItemsSource = new List<string> { "Brankář", "Obránce", "Záložník", "Útočník" };

        if (playerToEdit == null)
        {
            player = new Player();
            isNew = true;
        }
        else
        {
            player = playerToEdit;
            isNew = false;
        }

        ShowPlayer();
    }

    // Vyplní formulář údaji hráče
    private void ShowPlayer()
    {
        if (isNew)
        {
            ModeLabel.Text = "NOVÝ HRÁČ";
            TitleLabel.Text = "Nový hráč";
            DeleteButton.IsVisible = false;
        }
        else
        {
            ModeLabel.Text = "ÚPRAVA HRÁČE";
            TitleLabel.Text = player.FullName;
            DeleteButton.IsVisible = true;
            NumberEntry.Text = player.JerseyNumber.ToString();
        }

        FirstNameEntry.Text = player.FirstName;
        LastNameEntry.Text = player.LastName;
        PositionPicker.SelectedIndex = (int)player.Position;
        NoteEditor.Text = player.Note;

        // Datum narození je nepovinné, prázdné pole = datum není zadané
        if (player.BirthDate != null)
            BirthDateEntry.Text = player.BirthDate.Value.ToString("d.M.yyyy");

        ShowRatings();
    }

    // Předchozí hodnocení hráče ze zápasů (u nového hráče se neukazuje)
    private void ShowRatings()
    {
        RatingsSection.IsVisible = !isNew;
        if (isNew)
            return;

        List<RatingRecord> records = RatingHistory.ForPlayer(player.Id, MatchStorage.LoadMatches());
        BindableLayout.SetItemsSource(RatingsLayout, records);
        NoRatingsLabel.IsVisible = records.Count == 0;

        double? average = RatingHistory.Average(records);
        AverageLabel.Text = average == null ? "" : "průměr " + average.Value.ToString("0.0", new CultureInfo("cs-CZ"));
    }

    // Převede text z pole "Datum narození" na datum.
    // Vrací true, když je text v pořádku (nebo prázdný), a false při chybě.
    // Do errorMessage zapíše, co je špatně.
    private static bool TryReadBirthDate(string? text, out DateTime? birthDate, out string errorMessage)
    {
        birthDate = null;
        errorMessage = "";

        // Mezery odstraníme, aby fungovalo "15.3.2010" i "15. 3. 2010"
        string value = (text ?? "").Replace(" ", "");
        if (value == "")
            return true;   // nevyplněno = v pořádku, datum je nepovinné

        DateTime date;
        if (!DateTime.TryParseExact(value, "d.M.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            errorMessage = "Zadejte datum ve tvaru den.měsíc.rok, např. 15.3.2010.";
            return false;
        }

        if (date > DateTime.Today)
        {
            errorMessage = "Datum narození nemůže být v budoucnosti.";
            return false;
        }

        // Rozumný rozsah: hráči mladší než 3 roky nebo starší než 80 let nedávají smysl
        if (date > DateTime.Today.AddYears(-3) || date < DateTime.Today.AddYears(-80))
        {
            errorMessage = "Zkontrolujte rok narození, hráč by měl mít 3 až 80 let.";
            return false;
        }

        birthDate = date;
        return true;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string firstName = FirstNameEntry.Text?.Trim() ?? "";
        string lastName = LastNameEntry.Text?.Trim() ?? "";

        // Kontrola, že je vyplněné jméno a příjmení
        if (firstName == "" || lastName == "")
        {
            await DisplayAlertAsync("Chybí údaje", "Vyplňte jméno i příjmení hráče.", "OK");
            return;
        }

        // Kontrola čísla dresu (musí to být číslo 1 až 99)
        int number;
        if (!int.TryParse(NumberEntry.Text, out number) || number < 1 || number > 99)
        {
            await DisplayAlertAsync("Číslo dresu", "Zadejte číslo dresu od 1 do 99.", "OK");
            return;
        }

        // Kontrola data narození (nepovinné, ale když je vyplněné, musí dávat smysl)
        DateTime? birthDate;
        string birthDateError;
        if (!TryReadBirthDate(BirthDateEntry.Text, out birthDate, out birthDateError))
        {
            await DisplayAlertAsync("Datum narození", birthDateError, "OK");
            return;
        }

        List<Player> players = PlayerStorage.LoadPlayers();

        // Dva hráči nemůžou mít stejné číslo dresu
        foreach (Player p in players)
        {
            if (p.JerseyNumber == number && p.Id != player.Id)
            {
                await DisplayAlertAsync("Číslo dresu", "Číslo " + number + " už má " + p.FullName + ".", "OK");
                return;
            }
        }

        // Přepíšeme údaje z formuláře do hráče
        player.FirstName = firstName;
        player.LastName = lastName;
        player.JerseyNumber = number;
        player.Position = (PlayerPosition)PositionPicker.SelectedIndex;
        player.BirthDate = birthDate;
        player.Note = NoteEditor.Text?.Trim() ?? "";

        if (isNew)
        {
            players.Add(player);
        }
        else
        {
            // Najdeme hráče podle Id a nahradíme ho upravenou verzí
            int index = players.FindIndex(p => p.Id == player.Id);
            players[index] = player;
        }

        PlayerStorage.SavePlayers(players);

        // Návrat zpět na soupisku
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        // Zeptáme se, jestli to trenér myslí vážně
        bool answer = await DisplayAlertAsync("Odebrat hráče",
            "Opravdu odebrat hráče " + player.FullName + " ze soupisky?", "Odebrat", "Zrušit");

        if (answer == false)
            return;

        List<Player> players = PlayerStorage.LoadPlayers();
        players.RemoveAll(p => p.Id == player.Id);
        PlayerStorage.SavePlayers(players);

        // Hráče musíme odebrat i z docházky na trénincích
        List<Training> trainings = TrainingStorage.LoadTrainings();
        foreach (Training training in trainings)
        {
            training.AttendingPlayerIds.Remove(player.Id);
        }
        TrainingStorage.SaveTrainings(trainings);

        // ...a ze sestav a hodnocení zápasů
        List<Match> matches = MatchStorage.LoadMatches();
        foreach (Match match in matches)
        {
            match.RemovePlayer(player.Id);
        }
        MatchStorage.SaveMatches(matches);

        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
