using TrenerApp.Core.Models;
using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Formulář zápasu: údaje o zápasu + výběr základní sestavy ze soupisky
public partial class MatchEditPage : ContentPage
{
    private Match match;      // zápas, který upravujeme
    private bool isNew;       // true = nový zápas
    private List<LineupRow> rows = new List<LineupRow>();   // řádky sestavy

    // Když přijde null, jde o nový zápas
    public MatchEditPage(Match? matchToEdit)
    {
        InitializeComponent();

        PlacePicker.ItemsSource = new List<string> { "Doma", "Venku" };

        if (matchToEdit == null)
        {
            match = new Match();
            isNew = true;
        }
        else
        {
            match = matchToEdit;
            isNew = false;
        }

        ShowMatch();
    }

    // Vyplní formulář údaji zápasu
    private void ShowMatch()
    {
        ModeLabel.Text = isNew ? "NOVÝ ZÁPAS" : "ÚPRAVA ZÁPASU";
        DeleteButton.IsVisible = !isNew;

        OpponentEntry.Text = match.Opponent;
        MatchDatePicker.Date = match.Date;
        StartTimePicker.Time = match.StartTime;
        PlacePicker.SelectedIndex = match.IsHome ? 0 : 1;

        // Vybírat jde jen z hráčů, kteří jsou na soupisce
        List<Player> players = PlayerStorage.LoadPlayers();
        rows = new List<LineupRow>();
        for (int i = 0; i < players.Count; i++)
        {
            LineupRow row = new LineupRow();
            row.Player = players[i];
            row.IsStarting = match.StartingPlayerIds.Contains(players[i].Id);
            row.ShowLine = i > 0;
            rows.Add(row);
        }
        BindableLayout.SetItemsSource(LineupLayout, rows);

        UpdateLineupLabel();
    }

    // Např. "9 z 11 vybráno"
    private void UpdateLineupLabel()
    {
        LineupLabel.Text = rows.Count(r => r.IsStarting) + " z " + Match.MaxStarters + " vybráno";
    }

    private async void OnLineupChanged(object? sender, CheckedChangedEventArgs e)
    {
        CheckBox checkBox = (CheckBox)sender!;
        if (checkBox.BindingContext is not LineupRow row)
            return;

        row.IsStarting = e.Value;

        // Dvanáctého hráče nepustíme, zaškrtnutí hned zrušíme
        if (e.Value && rows.Count(r => r.IsStarting) > Match.MaxStarters)
        {
            checkBox.IsChecked = false;
            row.IsStarting = false;
            UpdateLineupLabel();
            await DisplayAlertAsync("Plná sestava",
                "V základní sestavě může být nejvýše " + Match.MaxStarters + " hráčů.", "OK");
            return;
        }

        UpdateLineupLabel();
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string opponent = OpponentEntry.Text?.Trim() ?? "";
        if (opponent == "")
        {
            await DisplayAlertAsync("Chybí soupeř", "Vyplňte název soupeře.", "OK");
            return;
        }

        // Sestava bez brankáře jde uložit, ale trenéra na to upozorníme
        List<Player> starters = rows.Where(r => r.IsStarting).Select(r => r.Player).ToList();
        if (starters.Count > 0 && !starters.Any(p => p.Position == PlayerPosition.Goalkeeper))
        {
            bool save = await DisplayAlertAsync("Chybí brankář",
                "V základní sestavě není žádný brankář. Uložit i tak?", "Uložit", "Zpět");
            if (save == false)
                return;
        }

        // Přepíšeme údaje z formuláře do zápasu
        match.Opponent = opponent;
        match.Date = MatchDatePicker.Date ?? DateTime.Today;
        match.StartTime = StartTimePicker.Time ?? match.StartTime;
        match.IsHome = PlacePicker.SelectedIndex == 0;
        match.StartingPlayerIds = starters.Select(p => p.Id).ToList();

        // Kdo už v sestavě není, nemůže mít ani hodnocení
        match.Ratings.RemoveAll(r => !match.StartingPlayerIds.Contains(r.PlayerId));

        List<Match> matches = MatchStorage.LoadMatches();
        if (isNew)
        {
            matches.Add(match);
        }
        else
        {
            int index = matches.FindIndex(m => m.Id == match.Id);
            matches[index] = match;
        }
        MatchStorage.SaveMatches(matches);

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Smazat zápas",
            "Opravdu smazat zápas proti " + match.Opponent + "?", "Smazat", "Zrušit");

        if (answer == false)
            return;

        List<Match> matches = MatchStorage.LoadMatches();
        matches.RemoveAll(m => m.Id == match.Id);
        MatchStorage.SaveMatches(matches);

        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
