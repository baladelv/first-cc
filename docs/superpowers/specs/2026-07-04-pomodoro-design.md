# 桌面番茄钟 — 设计规格

> 日期：2026-07-04  
> 状态：已确认

---

## 概述

一款 Windows 原生极简番茄钟应用，使用 C# WPF + MVVM 模式构建。核心功能：25 分钟专注 + 5 分钟休息的循环计时器，开始/暂停/重置操作，时间到自动切换阶段并弹出系统通知。

---

## 技术选型

| 项目 | 选择 |
|---|---|
| 平台 | Windows 10/11 |
| 框架 | .NET 8.0 / WPF |
| 架构模式 | MVVM（数据绑定 + 命令） |
| 定时器 | `DispatcherTimer`（1 秒精度） |
| 通知 | Windows Toast 通知 |
| 设置持久化 | `Properties.Settings.Default` |

---

## 窗口布局

固定大小窗口（约 320×400），不可调整大小。

```
┌─────────────────────────────┐
│         🍅 番茄钟            │
│                             │
│       ╭───────────╮         │
│       │   25:00   │         │  ← 大号倒计时显示
│       │  专注时间  │         │  ← 当前阶段标签
│       ╰───────────╯         │
│                             │
│        🍅 × 3              │  ← 已完成番茄计数
│                             │
│    [ ▶ 开始 / ⏸ 暂停 ]     │  ← 主操作按钮
│    [ ↺ 重置 ]              │  ← 次要按钮
│                             │
│    ☐ 置顶    ⚙ 设置        │  ← 底部选项
└─────────────────────────────┘
```

- 专注阶段背景色：红色系（`#E74C3C`）
- 休息阶段背景色：绿色系（`#27AE60`）
- 倒计时字体：大号等宽数字
- 开始按钮在运行中文字切换为"暂停"

---

## 状态机

```
         开始 / 重置
    ┌─────────────────┐
    ▼                 │
  ┌──────┐  25分钟到  ┌──────┐
  │ 专注  │ ────────→ │ 休息  │
  │ 25分  │           │  5分  │
  └──────┘           └──────┘
      ▲                  │
      │    5分钟到        │
      └──────────────────┘
```

---

## 组件与数据流

```
MainWindow.xaml          ← 纯 XAML 布局，数据绑定
      ↕
MainViewModel.cs         ← 状态 + 命令（ICommand）
      ↕
TimerService.cs          ← 计时逻辑（DispatcherTimer）
      ↕
NotificationService.cs   ← 系统 Toast 通知
```

### 各层职责

| 层 | 做什么 | 不做什么 |
|---|---|---|
| **MainWindow.xaml** | 绑定属性、命令、样式 | 不写逻辑代码 |
| **MainViewModel** | 暴露 TimeDisplay、PhaseLabel、IsRunning 等属性；处理命令 | 不直接操作 Timer |
| **TimerService** | 每秒 Tick，通知 ViewModel；专注/休息自动切换 | 不关心 UI |
| **NotificationService** | 调用 Windows Toast API | 不关心计时逻辑 |

### 一次 Tick 的数据流

```
TimerService.Tick
  → 剩余秒数 -1
  → 通知 ViewModel 更新 TimeDisplay
  → UI 自动刷新（数据绑定）
  → 如果剩余 = 0：
      → 切换到下一阶段
      → NotificationService 弹出通知
      → 如果休息结束，番茄计数 +1
```

---

## 文件结构

```
Pomodoro/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── ViewModels/
│   └── MainViewModel.cs
├── Services/
│   ├── TimerService.cs
│   └── NotificationService.cs
├── Views/
│   └── SettingsWindow.xaml / SettingsWindow.xaml.cs
└── Properties/
    └── Settings.settings
```

---

## ViewModel 关键属性

| 属性 | 类型 | 说明 |
|---|---|---|
| `TimeDisplay` | `string` | `"MM:SS"` 格式 |
| `PhaseLabel` | `string` | `"专注时间"` 或 `"休息时间"` |
| `IsRunning` | `bool` | 控制按钮显示：开始 ↔ 暂停 |
| `IsFocusPhase` | `bool` | 控制背景色 |
| `PomodoroCount` | `int` | 已完成番茄数 |
| `StartCommand` | `ICommand` | 开始/暂停 |
| `ResetCommand` | `ICommand` | 重置 |
| `OpenSettingsCommand` | `ICommand` | 打开设置窗口 |

---

## 设置

通过 ⚙ 按钮打开 SettingsWindow，可调整：

- 专注时长（默认 25 分钟，范围 1-60）
- 休息时长（默认 5 分钟，范围 1-30）

保存到 `Properties.Settings.Default`，下次启动自动恢复。修改设置后重置当前计时。

---

## 边界情况处理

| 场景 | 处理方式 |
|---|---|
| 计时中关闭窗口 | 弹出确认框："计时正在进行，确定退出？" |
| 系统休眠/锁屏 | 用 `DateTime` 记录开始时刻，恢复时修正剩余秒数 |
| 计时到 0 | 自动切换阶段 + 弹通知 |
| 重复点击开始 | `IsRunning` 状态下按钮禁用/文字切换 |
| 设置中改时长 | 重置当前计时，用新时长重新开始 |

---

## 依赖项

- .NET 8.0 SDK
- WPF（Windows Presentation Foundation）
- `Microsoft.Toolkit.Uwp.Notifications`（NuGet，用于 Toast 通知）
