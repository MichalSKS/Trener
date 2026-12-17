using TrenerApp.Core.Services;

namespace TrenerApp;

// Zvuková a vibrační signalizace časovače. Zvuky jsou součástí aplikace
// (složka Resources/Raw), takže fungují bez internetu.
public static class TimerSignal
{
    private const string CountdownSound = "timer_countdown.wav";   // krátké cinknutí
    private const string WorkSound = "timer_work.wav";             // dva tóny nahoru
    private const string RestSound = "timer_rest.wav";             // dva tóny dolů
    private const string FinishSound = "timer_finish.wav";         // čtyři tóny nahoru

    // Zvuky načteme předem, aby první z nich nezazněl se zpožděním
    public static void Load()
    {
        foreach (string file in new[] { CountdownSound, WorkSound, RestSound, FinishSound })
        {
            try
            {
                LoadSound(file);
            }
            catch (Exception)
            {
                // Bez zvuku zůstává aspoň barevná signalizace
            }
        }
    }

    // Poslední 3 sekundy před změnou
    public static void Countdown()
    {
        Play(CountdownSound);
    }

    // Začátek intervalu, přestávky nebo konec: každý má svůj zvuk a k tomu vibrace
    public static void PhaseStarted(TimerPhase phase)
    {
        if (phase == TimerPhase.Work)
            Play(WorkSound);
        else if (phase == TimerPhase.Rest)
            Play(RestSound);
        else
            Play(FinishSound);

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

    private static void Play(string file)
    {
        try
        {
            PlaySound(file);
        }
        catch (Exception)
        {
            // Bez zvuku zůstává aspoň barevná signalizace
        }
    }

#if ANDROID
    private static Android.Media.SoundPool? pool;
    private static readonly Dictionary<string, int> sounds = new Dictionary<string, int>();

    private static void LoadSound(string file)
    {
        if (sounds.ContainsKey(file))
            return;

        // Media = hlasitost se řídí hlasitostí médií v telefonu
        pool ??= new Android.Media.SoundPool.Builder()
            .SetMaxStreams(2)!
            .SetAudioAttributes(new Android.Media.AudioAttributes.Builder()
                .SetUsage(Android.Media.AudioUsageKind.Media)!
                .SetContentType(Android.Media.AudioContentType.Sonification)!
                .Build())!
            .Build()!;

        using var asset = Android.App.Application.Context.Assets!.OpenFd(file);
        sounds[file] = pool.Load(asset, 1);
    }

    private static void PlaySound(string file)
    {
        pool?.Play(sounds[file], 1f, 1f, 1, 0, 1f);
    }
#elif WINDOWS
    private static readonly Dictionary<string, Windows.Media.Playback.MediaPlayer> sounds
        = new Dictionary<string, Windows.Media.Playback.MediaPlayer>();

    private static void LoadSound(string file)
    {
        if (sounds.ContainsKey(file))
            return;

        string path = Path.Combine(AppContext.BaseDirectory, file);
        sounds[file] = new Windows.Media.Playback.MediaPlayer
        {
            Source = Windows.Media.Core.MediaSource.CreateFromUri(new Uri(path))
        };
    }

    private static void PlaySound(string file)
    {
        sounds[file].PlaybackSession.Position = TimeSpan.Zero;
        sounds[file].Play();
    }
#else
    private static void LoadSound(string file) { }
    private static void PlaySound(string file) { }
#endif
}
