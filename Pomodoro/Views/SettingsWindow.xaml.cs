// Pomodoro/Views/SettingsWindow.xaml.cs
using System.Windows;

namespace Pomodoro.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        FocusBox.Text = Properties.Settings.Default.FocusMinutes.ToString();
        BreakBox.Text = Properties.Settings.Default.BreakMinutes.ToString();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(FocusBox.Text, out int f) &&
            int.TryParse(BreakBox.Text, out int b) &&
            f >= 1 && f <= 60 && b >= 1 && b <= 30)
        {
            Properties.Settings.Default.FocusMinutes = f;
            Properties.Settings.Default.BreakMinutes = b;
            Properties.Settings.Default.Save();
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show("请输入有效时长：专注 1-60 分钟，休息 1-30 分钟。",
                "输入错误", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
