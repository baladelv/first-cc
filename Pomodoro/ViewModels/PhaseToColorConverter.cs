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
