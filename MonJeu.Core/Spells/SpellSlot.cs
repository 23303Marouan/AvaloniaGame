namespace MonJeu.Core.Spells;

/// <summary>
/// A spell available in the game, with its reload time.
/// </summary>
public class SpellSlot
{
    private readonly ISpell spell;
    private double remainingCooldown;

    public SpellSlot(ISpell spell)
    {
        this.spell = spell;
        remainingCooldown = 0;
    }

    public ISpell Spell { get { return spell; } }

    public double RemainingCooldown { get { return remainingCooldown; } }

    public bool IsReady { get { return remainingCooldown <= 0; } }

    public void Update(double deltaSeconds)
    {
        remainingCooldown = Math.Max(0, remainingCooldown - deltaSeconds);
    }

    /// <returns>False when the spell is reloading or its target is missing.</returns>
    public bool TryCast(SpellContext context)
    {
        if (!IsReady || (spell.NeedsTarget && context.Target == null))
        {
            return false;
        }

        spell.Cast(context);
        remainingCooldown = spell.Cooldown;
        return true;
    }
}
