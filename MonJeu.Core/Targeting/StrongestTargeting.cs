using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>Targets the enemy with the most health left.</summary>
public class StrongestTargeting : TargetingStrategy
{
    public override string Id { get { return "strongest"; } }

    public override string Name { get { return "Le plus résistant"; } }

    /// <summary>The most health gives the lowest score.</summary>
    public override double Evaluate(Enemy enemy, Vector2D towerPosition)
    {
        return -enemy.Health;
    }
}
