// Pomodoro/Services/TimerService.cs
using System;
using System.Windows.Threading;

namespace Pomodoro.Services;

public class TimerService
{
    private readonly DispatcherTimer _timer;
    private DateTime _startedAt;
    private int _totalSeconds;
    private int _focusSeconds;
    private int _breakSeconds;

    public int RemainingSeconds { get; private set; }
    public bool IsFocusPhase { get; private set; } = true;
    public bool IsRunning => _timer.IsEnabled;
    public int PomodoroCount { get; private set; }

    public event Action? Tick;
    public event Action? PhaseChanged;

    public TimerService(int focusMinutes = 25, int breakMinutes = 5)
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;
        _focusSeconds = focusMinutes * 60;
        _breakSeconds = breakMinutes * 60;
        _totalSeconds = _focusSeconds;
        RemainingSeconds = _focusSeconds;
    }

    public void UpdateDurations(int focusMinutes, int breakMinutes)
    {
        _focusSeconds = focusMinutes * 60;
        _breakSeconds = breakMinutes * 60;
        Reset();
    }

    public void Start()
    {
        if (IsRunning) return;
        _startedAt = DateTime.Now;
        _timer.Start();
    }

    public void Pause()
    {
        if (!IsRunning) return;
        _timer.Stop();
    }

    public void Toggle()
    {
        if (IsRunning) Pause();
        else Start();
    }

    public void Reset()
    {
        _timer.Stop();
        var wasBreakPhase = !IsFocusPhase;
        IsFocusPhase = true;
        _totalSeconds = _focusSeconds;
        RemainingSeconds = _focusSeconds;
        PomodoroCount = 0;
        if (wasBreakPhase)
            PhaseChanged?.Invoke();
        Tick?.Invoke();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        var now = DateTime.Now;
        var elapsed = (int)(now - _startedAt).TotalSeconds;
        _startedAt = now;

        RemainingSeconds -= elapsed;
        if (RemainingSeconds < 0) RemainingSeconds = 0;

        Tick?.Invoke();

        if (RemainingSeconds <= 0)
        {
            SwitchPhase();
        }
    }

    private void SwitchPhase()
    {
        IsFocusPhase = !IsFocusPhase;

        if (IsFocusPhase)
        {
            _totalSeconds = _focusSeconds;
        }
        else
        {
            _totalSeconds = _breakSeconds;
            PomodoroCount++;
        }

        RemainingSeconds = _totalSeconds;
        PhaseChanged?.Invoke();
        Tick?.Invoke();
    }
}
