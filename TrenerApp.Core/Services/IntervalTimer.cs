using TrenerApp.Core.Models;

namespace TrenerApp.Core.Services;

// V jaké části se časovač právě nachází
public enum TimerPhase
{
    Prepare,    // krátká příprava před prvním intervalem
    Work,       // cvičí se
    Rest,       // přestávka
    Finished    // hotovo
}

// Logika intervalového časovače. Nic neví o obrazovce,
// jen počítá sekundy a přepíná interval a přestávku.
public class IntervalTimer
{
    public const int PrepareSeconds = 5;

    private readonly TimerSettings settings;

    public TimerPhase Phase { get; private set; } = TimerPhase.Prepare;
    public int Round { get; private set; } = 1;                      // kolikáté opakování běží
    public int SecondsLeft { get; private set; } = PrepareSeconds;   // kolik zbývá do konce části

    public IntervalTimer(TimerSettings settings)
    {
        this.settings = settings;
    }

    // Volá se jednou za sekundu. Vrátí true, když se přepnula část (např. interval -> přestávka).
    public bool Tick()
    {
        if (Phase == TimerPhase.Finished)
            return false;

        SecondsLeft--;
        if (SecondsLeft > 0)
            return false;

        NextPhase();
        return true;
    }

    private void NextPhase()
    {
        if (Phase == TimerPhase.Prepare)
        {
            StartWork();
        }
        else if (Phase == TimerPhase.Work && Round >= settings.Rounds)
        {
            // Po posledním intervalu už přestávka není
            Phase = TimerPhase.Finished;
            SecondsLeft = 0;
        }
        else if (Phase == TimerPhase.Work && settings.RestSeconds > 0)
        {
            Phase = TimerPhase.Rest;
            SecondsLeft = settings.RestSeconds;
        }
        else
        {
            // Konec přestávky (nebo intervalu bez přestávky) -> další opakování
            Round++;
            StartWork();
        }
    }

    private void StartWork()
    {
        Phase = TimerPhase.Work;
        SecondsLeft = settings.WorkSeconds;
    }

    // Celkový čas bez přípravy: intervaly + přestávky mezi nimi
    public static int TotalSeconds(TimerSettings settings)
    {
        return settings.Rounds * settings.WorkSeconds + (settings.Rounds - 1) * settings.RestSeconds;
    }

    // Převede sekundy na text "1:05"
    public static string Format(int seconds)
    {
        return seconds / 60 + ":" + (seconds % 60).ToString("00");
    }
}
