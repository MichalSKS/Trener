using System.ComponentModel;
using TrenerApp.Core.Models;

namespace TrenerApp.Views;

// Jeden řádek na obrazovce hodnocení: hráč + pět hvězdiček.
// INotifyPropertyChanged = po klepnutí se hvězdičky na obrazovce samy překreslí.
public class RatingRow : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public Player Player { get; set; } = new Player();
    public bool ShowLine { get; set; }        // oddělovací čára nad řádkem (u prvního ne)

    private int stars;                        // 0 = bez hodnocení
    public int Stars
    {
        get => stars;
        set
        {
            stars = value;
            // Prázdný název = změnily se všechny vlastnosti
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }
    }

    // např. "1 · Brankář"
    public string InfoLabel => Player.JerseyNumber + " · " + Player.PositionLabel;

    // Obrázky jednotlivých hvězdiček
    public string Star1 => StarImage(1);
    public string Star2 => StarImage(2);
    public string Star3 => StarImage(3);
    public string Star4 => StarImage(4);
    public string Star5 => StarImage(5);

    private string StarImage(int number) => number <= Stars ? "ic_star_full.png" : "ic_star_empty.png";
}
