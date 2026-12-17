using TrenerApp.Core.Models;
using TrenerApp.Core.Services;

namespace TrenerApp.Views;

// Intervalový časovač: střídá interval a přestávku, změnu ohlásí barvou, zvukem a vibrací
public partial class TimerPage : ContentPage
{
    private readonly TimerSettings settings;
    private readonly IDispatcherTimer clock;   // "tikání", které obnovuje obrazovku
    private IntervalTimer? timer;              // null = časovač není spuštěný
    private DateTime nextTick;                 // kdy má uběhnout další sekunda
    private TimeSpan pausedRest;               // kolik zbývalo do další sekundy při pozastavení
    private bool isLoading;                    // true = jen vyplňujeme obrazovku

    public TimerPage()
    {
        InitializeComponent();

        settings = TimerStorage.Load();
        TimerSignal.Load();

        clock = Dispatcher.CreateTimer();
        clock.Interval = TimeSpan.FromMilliseconds(100);
        clock.Tick += OnClockTick;

        isLoading = true;
        SoundSwitch.IsToggled = settings.SoundEnabled;
        isLoading = false;

        ShowState();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        StorageWarning.ShowIfAny(this);
    }

    // Při odchodu z obrazovky časovač zastavíme a displej může zase zhasnout
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopClock();
        ShowState();
    }

    // ---------- Odpočet ----------

    private void OnClockTick(object? sender, EventArgs e)
    {
        if (timer == null)
            return;

        // Sekundy počítáme podle skutečného času. Když se obrazovka na chvíli zasekne,
        // cyklus zmeškané sekundy dožene a časovač se nezpozdí.
        bool phaseChanged = false;
        bool secondPassed = false;
        while (timer.Phase != TimerPhase.Finished && DateTime.UtcNow >= nextTick)
        {
            if (timer.Tick())
                phaseChanged = true;
            nextTick += TimeSpan.FromSeconds(1);
            secondPassed = true;
        }

        if (secondPassed == false)
            return;

        if (settings.SoundEnabled)
        {
            if (phaseChanged)
                TimerSignal.PhaseStarted(timer.Phase);
            else if (timer.SecondsLeft <= 3)
                TimerSignal.Countdown();
        }

        if (timer.Phase == TimerPhase.Finished)
            StopClock();

        ShowState();
    }

    private void StartClock(TimeSpan untilNextTick)
    {
        nextTick = DateTime.UtcNow + untilNextTick;
        DeviceDisplay.Current.KeepScreenOn = true;   // displej během cvičení nezhasne
        clock.Start();
    }

    private void StopClock()
    {
        if (clock.IsRunning)
            pausedRest = nextTick - DateTime.UtcNow;

        clock.Stop();
        DeviceDisplay.Current.KeepScreenOn = false;
    }

    // ---------- Tlačítka ----------

    // Jedno tlačítko: Spustit -> Pozastavit -> Pokračovat
    private void OnStartClicked(object? sender, EventArgs e)
    {
        if (clock.IsRunning)
        {
            StopClock();
        }
        else if (timer == null || timer.Phase == TimerPhase.Finished)
        {
            timer = new IntervalTimer(settings);
            StartClock(TimeSpan.FromSeconds(1));
        }
        else
        {
            StartClock(pausedRest);
        }

        ShowState();
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        StopClock();
        timer = null;
        ShowState();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // ---------- Nastavení ----------

    private void OnWorkMinus(object? sender, EventArgs e) => ChangeSettings(-5, 0, 0);
    private void OnWorkPlus(object? sender, EventArgs e) => ChangeSettings(5, 0, 0);
    private void OnRestMinus(object? sender, EventArgs e) => ChangeSettings(0, -5, 0);
    private void OnRestPlus(object? sender, EventArgs e) => ChangeSettings(0, 5, 0);
    private void OnRoundsMinus(object? sender, EventArgs e) => ChangeSettings(0, 0, -1);
    private void OnRoundsPlus(object? sender, EventArgs e) => ChangeSettings(0, 0, 1);

    // Změní nastavení, pohlídá rozsah a rovnou ho uloží do JSON
    private void ChangeSettings(int work, int rest, int rounds)
    {
        settings.WorkSeconds = Math.Clamp(settings.WorkSeconds + work, 5, 600);
        settings.RestSeconds = Math.Clamp(settings.RestSeconds + rest, 0, 600);
        settings.Rounds = Math.Clamp(settings.Rounds + rounds, 1, 50);
        TimerStorage.Save(settings);

        timer = null;   // po změně se ukáže nový celkový čas
        ShowState();
    }

    private void OnSoundToggled(object? sender, ToggledEventArgs e)
    {
        if (isLoading)
            return;

        settings.SoundEnabled = e.Value;
        TimerStorage.Save(settings);
    }

    // ---------- Zobrazení ----------

    private void ShowState()
    {
        WorkLabel.Text = IntervalTimer.Format(settings.WorkSeconds);
        RestLabel.Text = IntervalTimer.Format(settings.RestSeconds);
        RoundsLabel.Text = settings.Rounds + "×";

        bool active = timer != null && timer.Phase != TimerPhase.Finished;
        SettingsCard.IsVisible = !active;
        ResetButton.IsVisible = active;

        if (clock.IsRunning)
            StartButton.Text = "Pozastavit";
        else if (active)
            StartButton.Text = "Pokračovat";
        else
            StartButton.Text = "Spustit";

        if (timer == null)
        {
            ShowPanel("CELKEM", "#3D5163");
            TimeLabel.Text = IntervalTimer.Format(IntervalTimer.TotalSeconds(settings));
            RoundLabel.Text = "intervaly a přestávky";
            return;
        }

        TimeLabel.Text = IntervalTimer.Format(timer.SecondsLeft);
        RoundLabel.Text = "Opakování " + timer.Round + " z " + settings.Rounds;

        // Barvy: zelená = cvičí se, oranžová = přestávka, modrošedá = příprava a konec
        if (timer.Phase == TimerPhase.Work)
            ShowPanel("INTERVAL", "#17653F");
        else if (timer.Phase == TimerPhase.Rest)
            ShowPanel("PŘESTÁVKA", "#B45309");
        else if (timer.Phase == TimerPhase.Prepare)
            ShowPanel("PŘIPRAVTE SE", "#3D5163");
        else
            ShowPanel("HOTOVO", "#3D5163");
    }

    private void ShowPanel(string text, string color)
    {
        PhaseLabel.Text = text;
        TimerPanel.BackgroundColor = Color.FromArgb(color);
    }
}
