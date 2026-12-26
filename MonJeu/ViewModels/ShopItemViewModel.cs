using System;
using CommunityToolkit.Mvvm.ComponentModel;
using MonJeu.Core.Towers;

namespace MonJeu.ViewModels;

/// <summary>
/// A tower type the player can buy.
/// </summary>
public partial class ShopItemViewModel : ViewModelBase
{
    private readonly TowerDefinition definition;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Opacity))]
    private bool isAffordable = true;

    public ShopItemViewModel(TowerDefinition definition)
    {
        this.definition = definition;
    }

    public string Id { get { return definition.Id; } }

    public string Name { get { return definition.Name; } }

    public string Description { get { return definition.Description; } }

    public string Color { get { return definition.Color; } }

    public int Cost { get { return definition.BuildCost; } }

    public string CostText { get { return String.Format("{0} or", Cost); } }

    /// <summary>The towers the player cannot afford are faded.</summary>
    public double Opacity { get { return IsAffordable ? 1 : 0.45; } }
}
