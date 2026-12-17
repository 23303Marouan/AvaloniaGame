using System;
using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Common;
using MonJeu.Core.Towers;

namespace MonJeu.ViewModels;

/// <summary>
/// Display data of a tower built on the board.
/// </summary>
public partial class TowerViewModel : ViewModelBase
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    private readonly Tower model;
    private readonly Thickness tileMargin;

    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private string levelText = "";

    [ObservableProperty]
    private string statsText = "";

    [ObservableProperty]
    private string upgradeText = "";

    [ObservableProperty]
    private string sellText = "";

    [ObservableProperty]
    private double rangeDiameter;

    [ObservableProperty]
    private Thickness rangeMargin;

    public TowerViewModel(Tower model)
    {
        this.model = model;
        tileMargin = new Thickness(model.Cell.Column * BoardLayout.TileSize, model.Cell.Row * BoardLayout.TileSize, 0, 0);
        Refresh();
    }

    public Tower Model { get { return model; } }

    public string Name { get { return model.Definition.Name; } }

    public string Description { get { return model.Definition.Description; } }

    public string Color { get { return model.Definition.Color; } }

    /// <summary>Position of the tile on the board.</summary>
    public Thickness Margin { get { return tileMargin; } }

    public double Size { get { return BoardLayout.TileSize; } }

    /// <summary>Updates the values that change when the tower is upgraded.</summary>
    public void Refresh()
    {
        TowerLevel level = model.Level;
        LevelText = model.LevelNumber.ToString(French);
        StatsText = String.Format(
            French,
            "Niveau {0} · Dégâts {1:0.#} · Portée {2:0.#} · {3:0.#} tirs/s",
            model.LevelNumber, level.Damage, level.Range, level.FireRate);
        UpgradeText = model.CanUpgrade
            ? String.Format("Améliorer ({0} or)", model.UpgradeCost)
            : "Niveau maximum";
        SellText = String.Format("Vendre (+{0} or)", model.SellValue);

        RangeDiameter = level.Range * 2 * BoardLayout.TileSize;
        Vector2D center = model.Position;
        RangeMargin = new Thickness(
            (center.X - level.Range) * BoardLayout.TileSize,
            (center.Y - level.Range) * BoardLayout.TileSize,
            0,
            0);
    }
}
