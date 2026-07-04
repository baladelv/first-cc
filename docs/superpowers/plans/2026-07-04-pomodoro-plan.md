# 桌面番茄钟 — 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 构建一个 Windows WPF 极简番茄钟应用，支持 25 分钟专注 + 5 分钟休息循环计时，开始/暂停/重置操作，系统通知，以及可配置的时长设置。

**Architecture:** MVVM 模式，MainViewModel 作为核心状态中枢，TimerService 负责计时，NotificationService 负责系统通知，MainWindow 通过数据绑定驱动 UI，SettingsWindow 提供时长配置。

**Tech Stack:** .NET 8.0, WPF, C#, DispatcherTimer, Windows Toast Notifications, Properties.Settings

---

### Task 1: 创建 WPF 项目

**Files:**
- Create: `Pomodoro/Pomodoro.csproj`
- Create: `Pomodoro/App.xaml`
- Create: `Pomodoro/App.xaml.cs`
- Create: `Pomodoro/MainWindow.xaml`（临时占位）
- Create: `Pomodoro/MainWindow.xaml.cs`（临时占位）

- [ ] **Step 1: 使用 dotnet CLI 创建 WPF 项目**

```bash
cd c:/Users/28437/Desktop/first-cc
dotnet new wpf -n Pomodoro --framework net8.0
```

- [ ] **Step 2: 验证项目可编译运行**

```bash
cd Pomodoro
dotnet build
dotnet run
```

期望：弹出一个空白 WPF 窗口，关闭后无报错。

- [ ] **Step 3: 创建子目录结构**

```bash
mkdir ViewModels Services Views
```

- [ ] **Step 4: 安装 NuGet 依赖（Toast 通知）**

```bash
dotnet add package Microsoft.Toolkit.Uwp.Notifications --version 7.1.3
```

- [ ] **Step 5: Commit**

```bash
git init
git add .
git commit -m "chore: create WPF project with .NET 8.0"
```

---

### Task 2: 实现 TimerService

**Files:**
- Create: `Pomodoro/Services/TimerService.cs`

- [ ] **Step 1: 编写 TimerService**

```csharp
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
        IsFocusPhase = true;
        _totalSeconds = _focusSeconds;
        RemainingSeconds = _focusSeconds;
        PomodoroCount = 0;
        Tick?.Invoke();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        // 用实际经过时间修正，处理休眠/锁屏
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
```

- [ ] **Step 2: 验证编译**

```bash
dotnet build
```

期望：编译成功。

- [ ] **Step 3: Commit**

```bash
git add Pomodoro/Services/TimerService.cs
git commit -m "feat: add TimerService with focus/break cycle"
```

---

### Task 3: 实现 NotificationService

**Files:**
- Create: `Pomodoro/Services/NotificationService.cs`

- [ ] **Step 1: 编写 NotificationService**

```csharp
// Pomodoro/Services/NotificationService.cs
using Microsoft.Toolkit.Uwp.Notifications;

namespace Pomodoro.Services;

public class NotificationService
{
    public void ShowPhaseNotification(bool isFocusPhase)
    {
        var title = isFocusPhase ? "🍅 专注时间开始" : "☕ 休息时间开始";
        var message = isFocusPhase
            ? "休息结束，开始新的番茄！"
            : "专注结束，休息一下吧~";

        new ToastContentBuilder()
            .AddText(title)
            .AddText(message)
            .Show();
    }
}
```

- [ ] **Step 2: 验证编译**

```bash
dotnet build
```

期望：编译成功。

- [ ] **Step 3: Commit**

```bash
git add Pomodoro/Services/NotificationService.cs
git commit -m "feat: add NotificationService with toast notifications"
```

---

### Task 4: 实现 MainViewModel

**Files:**
- Create: `Pomodoro/ViewModels/MainViewModel.cs`

- [ ] **Step 1: 编写 MainViewModel**

```csharp
// Pomodoro/ViewModels/MainViewModel.cs
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Pomodoro.Services;
using Pomodoro.Views;

namespace Pomodoro.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly TimerService _timerService;
    private readonly NotificationService _notificationService;
    private readonly Window _owner;

    public MainViewModel(Window owner)
    {
        _owner = owner;
        _timerService = new TimerService(
            Properties.Settings.Default.FocusMinutes,
            Properties.Settings.Default.BreakMinutes
        );
        _notificationService = new NotificationService();

        _timerService.Tick += () =>
        {
            OnPropertyChanged(nameof(TimeDisplay));
            OnPropertyChanged(nameof(ProgressAngle));
        };

        _timerService.PhaseChanged += () =>
        {
            _notificationService.ShowPhaseNotification(_timerService.IsFocusPhase);
            OnPropertyChanged(nameof(PhaseLabel));
            OnPropertyChanged(nameof(IsFocusPhase));
            OnPropertyChanged(nameof(PomodoroCount));
            OnPropertyChanged(nameof(TimeDisplay));
        };

        StartCommand = new RelayCommand(_ => Toggle());
        ResetCommand = new RelayCommand(_ => Reset());
        OpenSettingsCommand = new RelayCommand(_ => OpenSettings());

        _owner.Closing += OnWindowClosing;
    }

    public string TimeDisplay
    {
        get
        {
            var total = TimeSpan.FromSeconds(_timerService.RemainingSeconds);
            return total.ToString(@"mm\:ss");
        }
    }

    public string PhaseLabel => _timerService.IsFocusPhase ? "专注时间" : "休息时间";
    public bool IsFocusPhase => _timerService.IsFocusPhase;
    public bool IsRunning => _timerService.IsRunning;

    public string StartButtonText => _timerService.IsRunning ? "⏸ 暂停" : "▶ 开始";

    public int PomodoroCount => _timerService.PomodoroCount;

    public double ProgressAngle
    {
        get
        {
            // 不做环形进度条则返回 360，这里预留接口
            return 360.0;
        }
    }

    public ICommand StartCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand OpenSettingsCommand { get; }

    private void Toggle()
    {
        _timerService.Toggle();
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StartButtonText));
    }

    private void Reset()
    {
        _timerService.Reset();
        OnPropertyChanged(nameof(IsRunning));
        OnPropertyChanged(nameof(StartButtonText));
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(PhaseLabel));
        OnPropertyChanged(nameof(IsFocusPhase));
        OnPropertyChanged(nameof(PomodoroCount));
    }

    private void OpenSettings()
    {
        var settingsWindow = new SettingsWindow();
        settingsWindow.Owner = _owner;
        var result = settingsWindow.ShowDialog();

        if (result == true)
        {
            _timerService.UpdateDurations(
                Properties.Settings.Default.FocusMinutes,
                Properties.Settings.Default.BreakMinutes
            );
            OnPropertyChanged(nameof(TimeDisplay));
            OnPropertyChanged(nameof(PhaseLabel));
            OnPropertyChanged(nameof(IsFocusPhase));
            OnPropertyChanged(nameof(PomodoroCount));
            OnPropertyChanged(nameof(IsRunning));
            OnPropertyChanged(nameof(StartButtonText));
        }
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_timerService.IsRunning)
        {
            var result = MessageBox.Show(
                "计时正在进行，确定退出？",
                "番茄钟",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }

    // INotifyPropertyChanged
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

// 简单的 RelayCommand 实现
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;

    public RelayCommand(Action<object?> execute) => _execute = execute;

    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute(parameter);

    public event EventHandler? CanExecuteChanged;
}
```

- [ ] **Step 2: 验证编译**

```bash
dotnet build
```

期望：编译成功。

- [ ] **Step 3: Commit**

```bash
git add Pomodoro/ViewModels/
git commit -m "feat: add MainViewModel with timer control logic"
```

---

### Task 5: 实现 SettingsWindow

**Files:**
- Create: `Pomodoro/Views/SettingsWindow.xaml`
- Create: `Pomodoro/Views/SettingsWindow.xaml.cs`

- [ ] **Step 1: 编写 SettingsWindow.xaml**

```xml
<!-- Pomodoro/Views/SettingsWindow.xaml -->
<Window x:Class="Pomodoro.Views.SettingsWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="设置" Height="200" Width="300"
        WindowStartupLocation="CenterOwner"
        ResizeMode="NoResize"
        WindowStyle="ToolWindow">
    <Grid Margin="20">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>

        <StackPanel Grid.Row="0" Margin="0,0,0,10">
            <TextBlock Text="专注时长（分钟）" Margin="0,0,0,4"/>
            <TextBox x:Name="FocusMinutesBox" Text="25" Width="80" HorizontalAlignment="Left"/>
        </StackPanel>

        <StackPanel Grid.Row="1" Margin="0,0,0,15">
            <TextBlock Text="休息时长（分钟）" Margin="0,0,0,4"/>
            <TextBox x:Name="BreakMinutesBox" Text="5" Width="80" HorizontalAlignment="Left"/>
        </StackPanel>

        <StackPanel Grid.Row="3" Orientation="Horizontal" HorizontalAlignment="Right">
            <Button Content="取消" Width="70" Margin="0,0,10,0" Click="Cancel_Click"/>
            <Button Content="保存" Width="70" Click="Save_Click" IsDefault="True"/>
        </StackPanel>
    </Grid>
</Window>
```

- [ ] **Step 2: 编写 SettingsWindow.xaml.cs**

```csharp
// Pomodoro/Views/SettingsWindow.xaml.cs
using System.Windows;

namespace Pomodoro.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        FocusMinutesBox.Text = Properties.Settings.Default.FocusMinutes.ToString();
        BreakMinutesBox.Text = Properties.Settings.Default.BreakMinutes.ToString();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(FocusMinutesBox.Text, out int focusMin) &&
            int.TryParse(BreakMinutesBox.Text, out int breakMin) &&
            focusMin >= 1 && focusMin <= 60 &&
            breakMin >= 1 && breakMin <= 30)
        {
            Properties.Settings.Default.FocusMinutes = focusMin;
            Properties.Settings.Default.BreakMinutes = breakMin;
            Properties.Settings.Default.Save();
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show(
                "请输入有效时长：专注 1-60 分钟，休息 1-30 分钟。",
                "输入错误",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
```

- [ ] **Step 3: 配置 Properties.Settings 默认值**

打开 `Pomodoro/Properties/Settings.settings`（如果文件不存在则会在第一次访问时自动创建），确认或编辑为：

```xml
<?xml version='1.0' encoding='utf-8'?>
<SettingsFile xmlns="http://schemas.microsoft.com/VisualStudio/2004/01/settings"
              CurrentProfile="(Default)">
  <Profiles>
    <Profile Name="(Default)">
      <Setting Name="FocusMinutes" Type="System.Int32" Scope="User">
        <Value Profile="(Default)">25</Value>
      </Setting>
      <Setting Name="BreakMinutes" Type="System.Int32" Scope="User">
        <Value Profile="(Default)">5</Value>
      </Setting>
    </Profile>
  </Profiles>
</SettingsFile>
```

- [ ] **Step 4: 验证编译**

```bash
dotnet build
```

期望：编译成功。

- [ ] **Step 5: Commit**

```bash
git add Pomodoro/Views/SettingsWindow.xaml Pomodoro/Views/SettingsWindow.xaml.cs Pomodoro/Properties/Settings.settings
git commit -m "feat: add SettingsWindow with duration configuration"
```

---

### Task 6: 实现 MainWindow UI

**Files:**
- Modify: `Pomodoro/MainWindow.xaml`
- Modify: `Pomodoro/MainWindow.xaml.cs`

- [ ] **Step 1: 编写 MainWindow.xaml**

```xml
<!-- Pomodoro/MainWindow.xaml -->
<Window x:Class="Pomodoro.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:vm="clr-namespace:Pomodoro.ViewModels"
        Title="🍅 番茄钟" Height="400" Width="320"
        WindowStartupLocation="CenterScreen"
        ResizeMode="NoResize"
        WindowStyle="None"
        AllowsTransparency="True"
        Background="Transparent">
    <Window.Resources>
        <!-- 专注阶段颜色 -->
        <SolidColorBrush x:Key="FocusColor" Color="#E74C3C"/>
        <SolidColorBrush x:Key="BreakColor" Color="#27AE60"/>
        <SolidColorBrush x:Key="BgColor" Color="#2C3E50"/>
        <SolidColorBrush x:Key="TextColor" Color="#ECF0F1"/>

        <!-- 阶段背景转换器 -->
        <vm:PhaseToColorConverter x:Key="PhaseToColorConverter"
                                   FocusColor="{StaticResource FocusColor}"
                                   BreakColor="{StaticResource BreakColor}"/>
    </Window.Resources>

    <!-- 主容器（圆角背景） -->
    <Border CornerRadius="16" Background="{StaticResource BgColor}"
            MouseLeftButtonDown="Border_MouseLeftButtonDown">
        <Grid Margin="20">
            <Grid.RowDefinitions>
                <RowDefinition Height="30"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="Auto"/>
            </Grid.RowDefinitions>

            <!-- 顶部拖拽区 + 关闭按钮 -->
            <StackPanel Grid.Row="0" Orientation="Horizontal" HorizontalAlignment="Right">
                <Button Content="✕" Width="30" Height="30"
                        Background="Transparent" Foreground="{StaticResource TextColor}"
                        BorderThickness="0" FontSize="16"
                        Click="CloseButton_Click"
                        Cursor="Hand"/>
            </StackPanel>

            <!-- 倒计时区域 -->
            <StackPanel Grid.Row="1" VerticalAlignment="Center" HorizontalAlignment="Center">
                <TextBlock Text="{Binding TimeDisplay}"
                           FontSize="64" FontWeight="Bold" FontFamily="Consolas"
                           Foreground="{StaticResource TextColor}"
                           HorizontalAlignment="Center"/>
                <TextBlock Text="{Binding PhaseLabel}"
                           FontSize="18"
                           Foreground="{Binding IsFocusPhase,
                               Converter={StaticResource PhaseToColorConverter}}"
                           HorizontalAlignment="Center" Margin="0,8,0,0"/>
            </StackPanel>

            <!-- 番茄计数 -->
            <StackPanel Grid.Row="2" Orientation="Horizontal"
                        HorizontalAlignment="Center" Margin="0,10,0,15">
                <TextBlock Text="🍅 × " FontSize="16" Foreground="{StaticResource TextColor}"/>
                <TextBlock Text="{Binding PomodoroCount}"
                           FontSize="16" FontWeight="Bold"
                           Foreground="{StaticResource TextColor}"/>
            </StackPanel>

            <!-- 操作按钮 -->
            <StackPanel Grid.Row="3" HorizontalAlignment="Center">
                <Button Content="{Binding StartButtonText}"
                        Command="{Binding StartCommand}"
                        Width="140" Height="40" Margin="0,0,0,8"
                        FontSize="16"
                        Background="{StaticResource FocusColor}"
                        Foreground="White" BorderThickness="0"
                        Cursor="Hand">
                    <Button.Resources>
                        <Style TargetType="Border">
                            <Setter Property="CornerRadius" Value="8"/>
                        </Style>
                    </Button.Resources>
                </Button>
                <Button Content="↺ 重置"
                        Command="{Binding ResetCommand}"
                        Width="140" Height="36"
                        FontSize="14"
                        Background="Transparent"
                        Foreground="{StaticResource TextColor}"
                        BorderBrush="#555" BorderThickness="1"
                        Cursor="Hand">
                    <Button.Resources>
                        <Style TargetType="Border">
                            <Setter Property="CornerRadius" Value="8"/>
                        </Style>
                    </Button.Resources>
                </Button>
            </StackPanel>

            <!-- 底部：置顶 + 设置 -->
            <StackPanel Grid.Row="4" Orientation="Horizontal"
                        HorizontalAlignment="Center" Margin="0,15,0,0">
                <Button Content="⚙ 设置"
                        Command="{Binding OpenSettingsCommand}"
                        Background="Transparent"
                        Foreground="#888" BorderThickness="0"
                        FontSize="12" Cursor="Hand"/>
            </StackPanel>
        </Grid>
    </Border>
</Window>
```

- [ ] **Step 2: 编写 MainWindow.xaml.cs**

```csharp
// Pomodoro/MainWindow.xaml.cs
using System.Windows;
using System.Windows.Input;
using Pomodoro.ViewModels;

namespace Pomodoro;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(this);
    }

    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            // 双击最大化/还原（此应用不支持调整大小，仅做切换）
        }
        else
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
```

- [ ] **Step 3: 添加 PhaseToColorConverter**

```csharp
// Pomodoro/ViewModels/PhaseToColorConverter.cs
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Pomodoro.ViewModels;

public class PhaseToColorConverter : IValueConverter
{
    public Brush FocusColor { get; set; } = new SolidColorBrush(Colors.Red);
    public Brush BreakColor { get; set; } = new SolidColorBrush(Colors.Green);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is true ? FocusColor : BreakColor;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
```

- [ ] **Step 4: 验证编译和运行**

```bash
dotnet build
dotnet run
```

期望：出现番茄钟窗口，点击开始按钮倒计时正常运行，阶段切换时弹出通知，关闭窗口时有确认提示。

- [ ] **Step 5: Commit**

```bash
git add Pomodoro/MainWindow.xaml Pomodoro/MainWindow.xaml.cs Pomodoro/ViewModels/PhaseToColorConverter.cs
git commit -m "feat: implement MainWindow UI with MVVM bindings"
```

---

### Task 7: 最终验证与整理

- [ ] **Step 1: 完整编译**

```bash
dotnet build
```

期望：0 错误，0 警告。

- [ ] **Step 2: 手动冒烟测试**

```bash
dotnet run
```

逐项检查：
1. 窗口显示倒计时 `25:00`，"专注时间" 标签，番茄计数 `0`
2. 点击"开始"→ 倒计时运行，按钮变为"暂停"
3. 点击"暂停"→ 倒计时停止，按钮变回"开始"
4. 点击"重置"→ 回到 `25:00`，计数归零
5. 等待计时到 0（或临时设置短时长测试）→ 自动切换到休息阶段，弹出通知
6. 点击"设置"→ 弹出设置窗口，修改时长保存 → 计时重置为新时长
7. 计时中关闭窗口 → 弹出确认框

- [ ] **Step 3: 最终 Commit**

```bash
git add .
git commit -m "chore: final polish and verification"
```
