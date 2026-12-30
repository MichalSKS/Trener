using System.Globalization;
using System.Text.Json.Serialization;

namespace TrenerApp.Core.Models;

// Jeden zápas včetně základní sestavy, výsledku a hodnocení hráčů
public class Match
{
    public const int MaxStarters = 11;   // víc hráčů v základní sestavě být nemůže

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Opponent { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan StartTime { get; set; } = new TimeSpan(10, 0, 0);
    public bool IsHome { get; set; } = true;    // true = hrajeme doma

    // Základní sestava = seznam Id hráčů ze soupisky
    public List<Guid> StartingPlayerIds { get; set; } = new List<Guid>();

    // Výsledek, null = ještě není zadaný
    public int? OurGoals { get; set; }
    public int? OpponentGoals { get; set; }

    // Hodnocení hráčů po zápase. Je tu jen hráč, který už hvězdičky dostal.
    public List<PlayerRating> Ratings { get; set; } = new List<PlayerRating>();

    // Vrátí počet hvězdiček hráče, 0 = není hodnocený
    public int GetStars(Guid playerId)
    {
        PlayerRating? rating = Ratings.Find(r => r.PlayerId == playerId);
        return rating == null ? 0 : rating.Stars;
    }

    // Odebere hráče ze sestavy i s jeho hodnocením
    public void RemovePlayer(Guid playerId)
    {
        StartingPlayerIds.Remove(playerId);
        Ratings.RemoveAll(r => r.PlayerId == playerId);
    }

    // Pomocné vlastnosti pro zobrazení, do JSON se neukládají
    private static readonly CultureInfo czech = new CultureInfo("cs-CZ");

    // např. "10:00 · Doma"
    [JsonIgnore]
    public string InfoLabel => StartTime.ToString(@"hh\:mm") + " · " + (IsHome ? "Doma" : "Venku");

    [JsonIgnore]
    public string DayLabel => Date.Day.ToString();

    [JsonIgnore]
    public string MonthLabel => Date.ToString("MMM", czech).ToUpper();

    // např. "9/11"
    [JsonIgnore]
    public string StartersLabel => StartingPlayerIds.Count + "/" + MaxStarters;

    // Hodnotit jde až zápas, který už začal
    [JsonIgnore]
    public bool IsPlayed => Date.Date + StartTime <= DateTime.Now;

    // např. "3 : 1", bez výsledku prázdný text
    [JsonIgnore]
    public string ResultLabel => OurGoals == null || OpponentGoals == null ? "" : OurGoals + " : " + OpponentGoals;

    // Text tlačítka v seznamu zápasů, např. "3 : 1 · Ohodnoceno 9/11"
    [JsonIgnore]
    public string RatingLabel
    {
        get
        {
            string text = Ratings.Count == 0
                ? "Ohodnotit hráče"
                : "Ohodnoceno " + Ratings.Count + "/" + StartingPlayerIds.Count;
            return ResultLabel == "" ? text : ResultLabel + " · " + text;
        }
    }
}
