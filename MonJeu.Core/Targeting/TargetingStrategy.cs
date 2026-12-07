using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Targeting;

/// <summary>
/// Abstract base class of the targeting strategies. The search loop is
/// written once here (no duplication); each subclass only says how an
/// enemy is scored by redefining <see cref="Evaluate"/>.
/// </summary>
public abstract class TargetingStrategy : ITargetingStrategy
{
    public abstract string Id { get; }

    public abstract string Name { get; }

    /// <summary>Returns the candidate with the lowest score (the first one when several are equal).</summary>
    public Enemy? SelectTarget(List<Enemy> candidates, Vector2D towerPosition)
    {
        Enemy? best = null;
        double bestScore = 0;
        foreach (Enemy enemy in candidates)
        {
            double score = Evaluate(enemy, towerPosition);
            if (best == null || score < bestScore)
            {
                best = enemy;
                bestScore = score;
            }
        }

        return best;
    }

    /// <summary>Score of an enemy: the lowest score is the preferred target.</summary>
    public abstract double Evaluate(Enemy enemy, Vector2D towerPosition);

    public override string ToString()
    {
        return Name;
    }
}
