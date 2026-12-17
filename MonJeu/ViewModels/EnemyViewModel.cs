using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.ViewModels;

/// <summary>
/// Display data of an enemy, refreshed on every frame.
/// </summary>
public partial class EnemyViewModel : ViewModelBase
{
    private readonly Enemy model;
    private readonly double size;

    [ObservableProperty]
    private Thickness margin;

    [ObservableProperty]
    private double healthWidth;

    [ObservableProperty]
    private bool isSlowed;

    [ObservableProperty]
    private bool isBurning;

    public EnemyViewModel(Enemy model)
    {
        this.model = model;
        size = model.Definition.Size * BoardLayout.TileSize;
        Refresh();
    }

    public Enemy Model { get { return model; } }

    public string Name { get { return model.Definition.Name; } }

    public string Color { get { return model.Definition.Color; } }

    public bool IsFlying { get { return model.IsFlying; } }

    public double Size { get { return size; } }

    public void Refresh()
    {
        Vector2D position = model.Position;
        Margin = new Thickness(
            position.X * BoardLayout.TileSize - size / 2,
            position.Y * BoardLayout.TileSize - size / 2,
            0,
            0);
        HealthWidth = size * (model.Health / model.MaxHealth);
        IsSlowed = model.HasEffect(SlowEffect.EffectId);
        IsBurning = model.HasEffect(BurnEffect.EffectId);
    }
}
