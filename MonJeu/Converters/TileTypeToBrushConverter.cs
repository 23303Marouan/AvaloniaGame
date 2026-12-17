using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using MonJeu.Core.Map;

namespace MonJeu.Converters;

/// <summary>
/// Gives the display color of a tile type. Keeps colors out of the view models.
/// </summary>
public class TileTypeToBrushConverter : IValueConverter
{
    private static readonly IBrush EmptyBrush = new SolidColorBrush(Color.Parse("#2E4A2E"));
    private static readonly IBrush BuildableBrush = new SolidColorBrush(Color.Parse("#6DA34D"));
    private static readonly IBrush PathBrush = new SolidColorBrush(Color.Parse("#C2A878"));
    private static readonly IBrush SpawnBrush = new SolidColorBrush(Color.Parse("#C0392B"));
    private static readonly IBrush BaseBrush = new SolidColorBrush(Color.Parse("#2E86C1"));

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (!(value is TileType))
        {
            return EmptyBrush;
        }

        TileType type = (TileType)value;
        if (type == TileType.Buildable)
        {
            return BuildableBrush;
        }

        if (type == TileType.Path)
        {
            return PathBrush;
        }

        if (type == TileType.Spawn)
        {
            return SpawnBrush;
        }

        if (type == TileType.Base)
        {
            return BaseBrush;
        }

        return EmptyBrush;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
