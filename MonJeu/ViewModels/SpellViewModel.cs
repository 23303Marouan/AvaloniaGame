using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonJeu.Core.Spells;

namespace MonJeu.ViewModels;

/// <summary>
/// A spell button, with its reload time. The click is passed to the game
/// screen, which decides what to do (cast now or wait for a target).
/// </summary>
public partial class SpellViewModel : ViewModelBase
{
    private readonly SpellSlot slot;
    private readonly Action<SpellViewModel> onCast;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CastCommand))]
    private bool isReady = true;

    [ObservableProperty]
    private string label = "";

    public SpellViewModel(SpellSlot slot, Action<SpellViewModel> onCast)
    {
        this.slot = slot;
        this.onCast = onCast;
        Refresh();
    }

    public SpellSlot Slot { get { return slot; } }

    public string Description { get { return slot.Spell.Description; } }

    public void Refresh()
    {
        IsReady = slot.IsReady;
        if (IsReady)
        {
            Label = slot.Spell.Name;
        }
        else
        {
            Label = String.Format("{0} ({1:0} s)", slot.Spell.Name, Math.Ceiling(slot.RemainingCooldown));
        }
    }

    [RelayCommand(CanExecute = nameof(IsReady))]
    private void Cast()
    {
        onCast(this);
    }
}
