using System.Globalization;
using System.Text.Json.Serialization;

namespace TrenerApp.Core.Models;

// Jeden zápas včetně základní sestavy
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
}
