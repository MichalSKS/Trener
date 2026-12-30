using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// Počítá historii a průměr hodnocení hráče z uložených zápasů.
// Průměr se nikam neukládá, takže vždy odpovídá aktuálním zápasům.
public static class RatingHistory
{
    // Všechna hodnocení hráče, nejnovější zápas je první
    public static List<RatingRecord> ForPlayer(Guid playerId, List<Match> matches)
    {
        List<RatingRecord> records = new List<RatingRecord>();

        foreach (Match match in matches.OrderByDescending(m => m.Date).ThenByDescending(m => m.StartTime))
        {
            int stars = match.GetStars(playerId);
            if (stars == 0)
                continue;   // v tomto zápase hráč hodnocení nemá

            records.Add(new RatingRecord
            {
                Date = match.Date,
                Opponent = match.Opponent,
                ResultLabel = match.ResultLabel,
                Stars = stars
            });
        }

        return records;
    }

    // Průměr hvězdiček, null = hráč ještě nebyl hodnocený
    public static double? Average(List<RatingRecord> records)
    {
        if (records.Count == 0)
            return null;

        return records.Average(r => r.Stars);
    }
}
