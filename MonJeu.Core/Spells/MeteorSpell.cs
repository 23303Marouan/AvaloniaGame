using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Spells;

/// <summary>
/// Drops a meteor on a point: area damage, then the enemies burn for a while.
/// Hits flying enemies too.
/// </summary>
public class MeteorSpell : Spell
{
    private readonly double damage;
    private readonly double radius;
    private readonly double burnDamagePerSecond;
    private readonly double burnDuration;

    public MeteorSpell(double damage, double radius, double burnDamagePerSecond, double burnDuration, double cooldown) :
        base("meteor", "Météorite", cooldown)
    {
        this.damage = damage;
        this.radius = radius;
        this.burnDamagePerSecond = burnDamagePerSecond;
        this.burnDuration = burnDuration;
    }

    /// <summary>The values used in the game.</summary>
    public MeteorSpell() : this(80, 1.5, 10, 3, 25)
    {
    }

    public override string Description
    {
        get { return String.Format("{0:0} dégâts dans un rayon de {1:0.#} case(s), puis brûlure.", damage, radius); }
    }

    public override bool NeedsTarget { get { return true; } }

    public override double Radius { get { return radius; } }

    /// <exception cref="ArgumentException">The context has no target point.</exception>
    public override void Cast(SpellContext context)
    {
        Vector2D? target = context.Target;
        if (target == null)
        {
            throw new ArgumentException("The meteor needs a target point.", nameof(context));
        }

        foreach (Enemy enemy in context.Enemies)
        {
            if (enemy.IsAlive && enemy.Position.DistanceTo(target) <= radius)
            {
                enemy.TakeDamage(damage, DamageType.Explosive);
                enemy.ApplyEffect(new BurnEffect(burnDamagePerSecond, burnDuration));
            }
        }
    }
}
