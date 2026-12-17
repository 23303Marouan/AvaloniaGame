using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace MonJeu.Converters;

/// <summary>
/// Turns a color written in the configuration files (for example "#3498DB") into a brush.
/// </summary>
public class HexToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        Color color;
        if (value is string && Color.TryParse((string)value, out color))
        {
            return new SolidColorBrush(color);
        }

        return Brushes.White;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
