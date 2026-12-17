using TrenerApp.Core.Models;

namespace TrenerApp.Views;

// Jeden řádek v sestavě: hráč ze soupisky + jestli je v základní sestavě
public class LineupRow
{
    public Player Player { get; set; } = new Player();
    public bool IsStarting { get; set; }      // zaškrtnuto = hráč je v základní sestavě
    public bool ShowLine { get; set; }        // oddělovací čára nad řádkem (u prvního ne)
}
