using System.Globalization;
using TrenerApp.Core.Models;
using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Po zápase: výsledek a hodnocení hráčů ze základní sestavy (1 až 5 hvězdiček)
public partial class MatchRatingPage : ContentPage
{
    private Match match;
    private List<RatingRow> rows = new List<RatingRow>();

    public MatchRatingPage(Match matchToRate)
    {
        InitializeComponent();

        match = matchToRate;
        ShowMatch();
    }

    private void ShowMatch()
    {
        OpponentLabel.Text = "vs. " + match.Opponent;
        DateLabel.Text = match.Date.ToString("d. MMMM yyyy", new CultureInfo("cs-CZ"))
                       + " · " + (match.IsHome ? "Doma" : "Venku");
        OurGoalsEntry.Text = match.OurGoals.ToString();
        OpponentGoalsEntry.Text = match.OpponentGoals.ToString();

        // Hodnotí se jen hráči, kteří byli v základní sestavě
        foreach (Player player in PlayerStorage.LoadPlayers())
        {
            if (!match.StartingPlayerIds.Contains(player.Id))
                continue;

            RatingRow row = new RatingRow();
            row.Player = player;
            row.Stars = match.GetStars(player.Id);
            row.ShowLine = rows.Count > 0;
            rows.Add(row);
        }
        BindableLayout.SetItemsSource(PlayersLayout, rows);

        PlayersCard.IsVisible = rows.Count > 0;
        HintLabel.Text = rows.Count > 0
            ? "Klepnutím na hvězdu ohodnotíte výkon hráče. Druhým klepnutím na stejnou hvězdu hodnocení zrušíte."
            : "Zápas nemá sestavu. Nejdřív ji vyberte v úpravě zápasu.";

        UpdateRatedLabel();
    }

    // Např. "9 z 11 ohodnoceno"
    private void UpdateRatedLabel()
    {
        RatedLabel.Text = rows.Count(r => r.Stars > 0) + " z " + rows.Count + " ohodnoceno";
    }

    private void OnStarClicked(object? sender, EventArgs e)
    {
        ImageButton button = (ImageButton)sender!;
        RatingRow row = (RatingRow)button.BindingContext;
        int number = int.Parse((string)button.CommandParameter);

        // Klepnutí na už vybraný počet hodnocení zruší
        row.Stars = row.Stars == number ? 0 : number;
        UpdateRatedLabel();
    }

    // Prázdné pole = null (výsledek není zadaný). Vrací false, když text není číslo 0 až 99.
    private static bool TryReadGoals(string? text, out int? goals)
    {
        goals = null;
        string value = text?.Trim() ?? "";
        if (value == "")
            return true;

        int number;
        if (!int.TryParse(value, out number) || number < 0 || number > 99)
            return false;

        goals = number;
        return true;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        int? ourGoals;
        int? opponentGoals;
        bool ourOk = TryReadGoals(OurGoalsEntry.Text, out ourGoals);
        bool opponentOk = TryReadGoals(OpponentGoalsEntry.Text, out opponentGoals);

        // Výsledek musí být celý, nebo vůbec
        if (!ourOk || !opponentOk || (ourGoals == null) != (opponentGoals == null))
        {
            await DisplayAlertAsync("Výsledek",
                "Zadejte góly obou týmů jako čísla 0 až 99, nebo nechte obě pole prázdná.", "OK");
            return;
        }

        match.OurGoals = ourGoals;
        match.OpponentGoals = opponentGoals;
        match.Ratings = new List<PlayerRating>();
        foreach (RatingRow row in rows)
        {
            if (row.Stars > 0)
                match.Ratings.Add(new PlayerRating { PlayerId = row.Player.Id, Stars = row.Stars });
        }

        List<Match> matches = MatchStorage.LoadMatches();
        int index = matches.FindIndex(m => m.Id == match.Id);
        matches[index] = match;
        MatchStorage.SaveMatches(matches);

        await Navigation.PopAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
