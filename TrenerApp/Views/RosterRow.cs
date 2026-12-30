using TrenerApp.Core.Models;

namespace TrenerApp.Views;

// Jeden řádek na soupisce: hráč + průměr jeho hodnocení ze zápasů
public class RosterRow
{
    public Player Player { get; set; } = new Player();
    public double? Average { get; set; }      // null = ještě nebyl hodnocený

    // Průměr zaokrouhlený na celé hvězdičky (3,5 -> 4)
    private int Stars => Average == null ? 0 : (int)Math.Round(Average.Value, MidpointRounding.AwayFromZero);

    public string FullStars => new string('★', Stars);
    public string EmptyStars => new string('★', PlayerRating.MaxStars - Stars);
}
