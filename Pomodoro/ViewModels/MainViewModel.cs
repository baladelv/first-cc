// Pomodoro/ViewModels/MainViewModel.cs
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Pomodoro.Services;

namespace Pomodoro.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly TimerService _timer;
    private readonly NotificationService _notify;
    private readonly Window _owner;

    public MainViewModel(Window owner)
    {
        _owner = owner;
        _timer = new TimerService(
            Properties.Settings.Default.FocusMinutes,
            Properties.Settings.Default.BreakMinutes
        );
        _notify = new NotificationService();

        _timer.Tick += () =>
        {
            OnPropertyChanged(nameof(TimeDisplay));
        };

        _timer.PhaseChanged += () =>
        {
            _notify.ShowPhaseNotification(_timer.IsFocusPhase);
            OnPropertyChanged(nameof(PhaseLabel));
            OnPropertyChanged(nameof(IsFocusPhase));
            OnPropertyChanged(nameof(PomodoroCount));
            OnPropertyChanged(nameof(TimeDisplay));
        };

        StartCommand = new RelayCommand(_ => Toggle());
        ResetCommand = new RelayCommand(_ => Reset());
        OpenSettingsCommand = new RelayCommand(_ => OpenSettings());

        _owner.Closing += (_, e) =>
        {
            if (_timer.IsRunning)
            {
                var result = MessageBox.Show(
                    "计时正在进行，确定退出？", "番茄钟",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                    e.Cancel = true;
            }
        };
    }

    public string TimeDisplay
    {
        get
        {
            var t = TimeSpan.FromSeconds(_timer.RemainingSeconds);
            return t.ToString(@"mm\:ss");
        }
    }

    public string PhaseLabel => _timer.IsFocusPhase ? "专注时间" : "休息时间";
    public bool IsFocusPhase => _timer.IsFocusPhase;
    public bool IsRunning => _timer.IsRunning;
    public string StartButtonText => _timer.IsRunning ? "⏸ 暂停" : "▶ 开始";
    public int PomodoroCount => _timer.PomodoroCount;

    public ICommand StartCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand OpenSettingsCommand { get; }

    private void Toggle()
    {
        _timer.Toggle();
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StartButtonText));
    }

    private void Reset()
    {
        _timer.Reset();
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StartButtonText));
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(PhaseLabel));
        OnPropertyChanged(nameof(IsFocusPhase));
        OnPropertyChanged(nameof(PomodoroCount));
    }

    private void OpenSettings()
    {
        var w = new Views.SettingsWindow { Owner = _owner };
        if (w.ShowDialog() == true)
        {
            _timer.UpdateDurations(
                Properties.Settings.Default.FocusMinutes,
                Properties.Settings.Default.BreakMinutes
            );
            RefreshAll();
        }
    }

    private void RefreshAll()
    {
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(PhaseLabel));
        OnPropertyChanged(nameof(IsFocusPhase));
        OnPropertyChanged(nameof(PomodoroCount));
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StartButtonText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    public RelayCommand(Action<object?> execute) => _execute = execute;
    public bool CanExecute(object? p) => true;
    public void Execute(object? p) => _execute(p);
    public event EventHandler? CanExecuteChanged;
}
