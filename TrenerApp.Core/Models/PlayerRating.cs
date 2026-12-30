namespace TrenerApp.Core.Models;

// Hodnocení jednoho hráče v jednom zápase (ukládá se uvnitř zápasu)
public class PlayerRating
{
    public const int MaxStars = 5;

    public Guid PlayerId { get; set; }
    public int Stars { get; set; }      // 1 až 5 hvězdiček
}
