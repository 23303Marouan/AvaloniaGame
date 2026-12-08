using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>
/// Sets the target of the wrapped attack on fire.
/// Parameters: <c>burnDamage</c> (damage per second, default 5)
/// and <c>burnDuration</c> (seconds, default 2).
/// </summary>
public class BurnAttackDecorator : AttackDecorator
{
    public const string DamageParameter = "burnDamage";
    public const string DurationParameter = "burnDuration";

    public BurnAttackDecorator(ITowerAttack inner) :
        base(inner)
    {
    }

    public override void AddEffect(Tower tower, Enemy target)
    {
        if (!target.IsAlive)
        {
            return;
        }

        double damage = tower.Definition.GetParameter(DamageParameter, 5);
        double duration = tower.Definition.GetParameter(DurationParameter, 2);
        target.ApplyEffect(new BurnEffect(damage, duration));
    }
}
