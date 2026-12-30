using TrenerApp.Core.Models;
using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Obrazovka se seznamem zápasů
public partial class MatchesPage : ContentPage
{
    public MatchesPage()
    {
        InitializeComponent();

        TeamLabel.Text = TeamInfo.Name.ToUpper();
    }

    // Seznam se obnoví pokaždé, když se obrazovka zobrazí (např. po uložení zápasu)
    protected override void OnAppearing()
    {
        base.OnAppearing();

        List<Match> matches = MatchStorage.LoadMatches();

        BindableLayout.SetItemsSource(MatchesLayout, matches);
        CountLabel.Text = matches.Count + " celkem";
        EmptyLabel.IsVisible = matches.Count == 0;

        StorageWarning.ShowIfAny(this);
    }

    // Klepnutí na zápas -> otevře se jeho detail se sestavou
    private async void OnMatchTapped(object? sender, TappedEventArgs e)
    {
        Border border = (Border)sender!;
        Match match = (Match)border.BindingContext;

        await Navigation.PushAsync(new MatchEditPage(match));
    }

    // Tlačítko u odehraného zápasu -> výsledek a hodnocení hráčů
    private async void OnRateClicked(object? sender, EventArgs e)
    {
        Button button = (Button)sender!;
        Match match = (Match)button.BindingContext;

        await Navigation.PushAsync(new MatchRatingPage(match));
    }

    // Tlačítko + -> nový zápas
    private async void OnAddClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new MatchEditPage(null));
    }
}
