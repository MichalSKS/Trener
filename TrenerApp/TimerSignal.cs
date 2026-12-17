namespace TrenerApp;

// Zvuková a vibrační signalizace časovače. Funguje bez internetu i bez zvukových souborů.
public static class TimerSignal
{
    // Krátké pípnutí: poslední 3 sekundy před změnou
    public static void Short()
    {
        Beep(120);
    }

    // Dlouhé pípnutí a vibrace: začátek intervalu, přestávky nebo konec
    public static void Long()
    {
        Beep(600);

        try
        {
            if (Vibration.Default.IsSupported)
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500));
        }
        catch (Exception)
        {
            // Když telefon vibrovat neumí, časovač musí běžet dál
        }
    }

#if ANDROID
    private static Android.Media.ToneGenerator? tone;
#endif

    private static void Beep(int milliseconds)
    {
        try
        {
#if ANDROID
            // Stream.Music = hlasitost se řídí hlasitostí médií, 100 = maximum
            tone ??= new Android.Media.ToneGenerator(Android.Media.Stream.Music, 100);
            tone.StartTone(Android.Media.Tone.Dtmf0, milliseconds);
#elif WINDOWS
            // Console.Beep čeká na konec tónu, proto běží mimo hlavní vlákno
            Task.Run(() => Console.Beep(880, milliseconds));
#endif
        }
        catch (Exception)
        {
            // Bez zvuku zůstává aspoň barevná signalizace
        }
    }
}
