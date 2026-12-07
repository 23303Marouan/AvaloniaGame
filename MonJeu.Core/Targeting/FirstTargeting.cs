using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>Targets the most advanced enemy, the closest to the base.</summary>
public class FirstTargeting : TargetingStrategy
{
    public override string Id { get { return "first"; } }

    public override string Name { get { return "Le plus avancé"; } }

    public override double Evaluate(Enemy enemy, Vector2D towerPosition)
    {
        return enemy.DistanceToBase;
    }
}
