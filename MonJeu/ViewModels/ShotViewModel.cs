using System;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Common;
using MonJeu.Core.Towers;

namespace MonJeu.ViewModels;

/// <summary>
/// A shot drawn as a line that fades out.
/// </summary>
public partial class ShotViewModel : ViewModelBase
{
    private readonly Shot model;
    private readonly Point start;
    private readonly Point end;

    [ObservableProperty]
    private double opacity = 1;

    public ShotViewModel(Shot model)
    {
        this.model = model;
        start = ToPoint(model.From);
        end = ToPoint(model.To);
    }

    public Shot Model { get { return model; } }

    public Point Start { get { return start; } }

    public Point End { get { return end; } }

    public string Color { get { return model.Color; } }

    public void Refresh()
    {
        Opacity = Math.Clamp(model.RemainingSeconds / Shot.LifetimeSeconds, 0, 1);
    }

    private static Point ToPoint(Vector2D position)
    {
        return new Point(position.X * BoardLayout.TileSize, position.Y * BoardLayout.TileSize);
    }
}
