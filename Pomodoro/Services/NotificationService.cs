// Pomodoro/Services/NotificationService.cs
using System.Windows.Forms;

namespace Pomodoro.Services;

public class NotificationService
{
    private readonly NotifyIcon _notifyIcon;

    public NotificationService()
    {
        _notifyIcon = new NotifyIcon
        {
            Visible = true,
            Icon = null
        };
    }

    public void ShowPhaseNotification(bool isFocusPhase)
    {
        var title = isFocusPhase ? "🍅 专注时间开始" : "☕ 休息时间开始";
        var message = isFocusPhase
            ? "休息结束，开始新的番茄！"
            : "专注结束，休息一下吧~";

        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
        _notifyIcon.ShowBalloonTip(3000);
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
