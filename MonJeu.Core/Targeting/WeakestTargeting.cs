using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>Targets the enemy with the least health left.</summary>
public class WeakestTargeting : TargetingStrategy
{
    public override string Id { get { return "weakest"; } }

    public override string Name { get { return "Le plus faible"; } }

    public override double Evaluate(Enemy enemy, Vector2D towerPosition)
    {
        return enemy.Health;
    }
}
