namespace TrenerApp.Core.Models;

// Jeden řádek v historii hodnocení hráče: který zápas a kolik dostal hvězdiček.
// Do souboru se neukládá, vždy se spočítá ze zápasů (viz RatingHistory).
public class RatingRecord
{
    public DateTime Date { get; set; }
    public string Opponent { get; set; } = string.Empty;
    public string ResultLabel { get; set; } = string.Empty;
    public int Stars { get; set; }

    // např. "25. 10. 2026 · 3 : 1", bez výsledku jen datum
    public string InfoLabel => Date.ToString("d. M. yyyy") + (ResultLabel == "" ? "" : " · " + ResultLabel);

    // Plné a prázdné hvězdičky zvlášť, protože mají jinou barvu
    public string FullStars => new string('★', Stars);
    public string EmptyStars => new string('★', PlayerRating.MaxStars - Stars);
}
