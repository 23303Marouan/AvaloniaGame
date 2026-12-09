using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Spells;

/// <summary>
/// Slows down every enemy on the board for a while.
/// </summary>
public class FreezeSpell : Spell
{
    private readonly double speedMultiplier;
    private readonly double duration;

    public FreezeSpell(double speedMultiplier, double duration, double cooldown) :
        base("freeze", "Blizzard", cooldown)
    {
        this.speedMultiplier = speedMultiplier;
        this.duration = duration;
    }

    /// <summary>The values used in the game.</summary>
    public FreezeSpell() : this(0.3, 4, 35)
    {
    }

    public override string Description
    {
        get { return String.Format("Ralentit tous les ennemis pendant {0:0} s.", duration); }
    }

    public override void Cast(SpellContext context)
    {
        foreach (Enemy enemy in context.Enemies)
        {
            if (enemy.IsAlive)
            {
                enemy.ApplyEffect(new SlowEffect(speedMultiplier, duration));
            }
        }
    }
}
