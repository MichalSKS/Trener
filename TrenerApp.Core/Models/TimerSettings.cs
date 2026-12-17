namespace TrenerApp.Core.Models;

// Nastavení intervalového časovače (aplikace si ho pamatuje i po restartu)
public class TimerSettings
{
    public int WorkSeconds { get; set; } = 30;    // délka intervalu
    public int RestSeconds { get; set; } = 15;    // délka přestávky (0 = bez přestávky)
    public int Rounds { get; set; } = 8;          // počet opakování
    public bool SoundEnabled { get; set; } = true;
}
