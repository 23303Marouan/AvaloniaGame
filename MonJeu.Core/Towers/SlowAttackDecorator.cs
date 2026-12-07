using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Towers;

/// <summary>
/// Adds a slow effect to the target of the wrapped attack.
/// Parameters: <c>slowFactor</c> (remaining part of the speed, default 0.5)
/// and <c>slowDuration</c> (seconds, default 1.5).
/// </summary>
public class SlowAttackDecorator : AttackDecorator
{
    public const string FactorParameter = "slowFactor";
    public const string DurationParameter = "slowDuration";

    public SlowAttackDecorator(ITowerAttack inner) :
        base(inner)
    {
    }

    public override void AddEffect(Tower tower, Enemy target)
    {
        if (!target.IsAlive)
        {
            return;
        }

        double factor = tower.Definition.GetParameter(FactorParameter, 0.5);
        double duration = tower.Definition.GetParameter(DurationParameter, 1.5);
        target.ApplyEffect(new SlowEffect(factor, duration));
    }
}
