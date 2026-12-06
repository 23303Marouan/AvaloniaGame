using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Effects;

/// <summary>
/// Deals damage over time to an enemy.
/// </summary>
public class BurnEffect : TimedEffect
{
    public const string EffectId = "burn";

    private readonly double damagePerSecond;

    public BurnEffect(double damagePerSecond, double durationSeconds) :
        base(durationSeconds)
    {
        if (damagePerSecond < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damagePerSecond), "The damage cannot be negative.");
        }

        this.damagePerSecond = damagePerSecond;
    }

    public override string Id { get { return EffectId; } }

    public override void Apply(Enemy enemy, double activeSeconds)
    {
        enemy.TakeDamage(damagePerSecond * activeSeconds, DamageType.Magic);
    }
}
