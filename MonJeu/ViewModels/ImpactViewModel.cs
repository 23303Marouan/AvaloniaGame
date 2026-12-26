using System;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Common;

namespace MonJeu.ViewModels;

/// <summary>
/// Explosion drawn where a spell hits. It is only an animation of the interface.
/// </summary>
public partial class ImpactViewModel : ViewModelBase
{
    public const double LifetimeSeconds = 0.6;

    private readonly double diameter;
    private readonly Thickness margin;
    private double remainingSeconds;

    [ObservableProperty]
    private double opacity = 1;

    public ImpactViewModel(Vector2D center, double radius)
    {
        diameter = radius * 2 * BoardLayout.TileSize;
        margin = new Thickness(
            (center.X - radius) * BoardLayout.TileSize,
            (center.Y - radius) * BoardLayout.TileSize,
            0,
            0);
        remainingSeconds = LifetimeSeconds;
    }

    public double Diameter { get { return diameter; } }

    public Thickness Margin { get { return margin; } }

    public bool IsFinished { get { return remainingSeconds <= 0; } }

    public void Update(double deltaSeconds)
    {
        remainingSeconds -= deltaSeconds;
        Opacity = Math.Clamp(remainingSeconds / LifetimeSeconds, 0, 1);
    }
}
