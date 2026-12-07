using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>Targets the enemy closest to the tower.</summary>
public class NearestTargeting : TargetingStrategy
{
    public override string Id { get { return "nearest"; } }

    public override string Name { get { return "Le plus proche"; } }

    public override double Evaluate(Enemy enemy, Vector2D towerPosition)
    {
        return enemy.Position.DistanceTo(towerPosition);
    }
}
