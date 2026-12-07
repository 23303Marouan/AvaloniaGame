using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;
using MonJeu.Core.Targeting;

namespace MonJeu.Core.Towers;

/// <summary>
/// A tower built on the board. Its attack and its targeting strategy are
/// objects given from outside (composition over inheritance): new kinds
/// of towers do not need any change in this class.
/// </summary>
public class Tower
{
    /// <summary>Percentage of the gold spent on a tower that is given back when it is sold.</summary>
    public const int SellRefundPercent = 70;

    private readonly TowerDefinition definition;
    private readonly GridPosition cell;
    private readonly Vector2D position;
    private readonly ITowerAttack attack;
    private ITargetingStrategy targeting;
    private int levelIndex;
    private int totalInvested;
    private double cooldown;

    public Tower(TowerDefinition definition, GridPosition cell, ITowerAttack attack, ITargetingStrategy targeting)
    {
        this.definition = definition;
        this.cell = cell;
        this.attack = attack;
        this.targeting = targeting;
        position = Vector2D.FromCell(cell);
        levelIndex = 0;
        totalInvested = definition.BuildCost;
        cooldown = 0;
    }

    public TowerDefinition Definition { get { return definition; } }

    public GridPosition Cell { get { return cell; } }

    public Vector2D Position { get { return position; } }

    /// <summary>Level shown to the player, starting at 1.</summary>
    public int LevelNumber { get { return levelIndex + 1; } }

    public TowerLevel Level { get { return definition.Levels[levelIndex]; } }

    public bool CanUpgrade { get { return levelIndex < definition.Levels.Count - 1; } }

    /// <summary>Price of the next level, or 0 at the last level.</summary>
    public int UpgradeCost
    {
        get
        {
            if (!CanUpgrade)
            {
                return 0;
            }

            return definition.Levels[levelIndex + 1].Cost;
        }
    }

    /// <summary>Gold spent on this tower (construction and upgrades).</summary>
    public int TotalInvested { get { return totalInvested; } }

    public int SellValue { get { return totalInvested * SellRefundPercent / 100; } }

    /// <summary>The targeting strategy can be changed at any time during the game.</summary>
    public ITargetingStrategy Targeting
    {
        get { return targeting; }
        set { targeting = value; }
    }

    /// <summary>Moves the tower to its next level. The gold is handled by the game session.</summary>
    /// <exception cref="InvalidOperationException">The tower is already at its last level.</exception>
    public void Upgrade()
    {
        if (!CanUpgrade)
        {
            throw new InvalidOperationException(String.Format("{0} is already at its last level.", definition.Name));
        }

        levelIndex++;
        totalInvested += Level.Cost;
    }

    /// <summary>True when the enemy is a valid target type (flying or not) and in range.</summary>
    public bool CanHit(Enemy enemy)
    {
        if (enemy.IsFlying && !definition.CanTargetFlying)
        {
            return false;
        }

        return enemy.Position.DistanceTo(position) <= Level.Range;
    }

    /// <summary>Reloads and shoots when an enemy is in range.</summary>
    /// <returns>The shot to draw, or null when the tower did not shoot.</returns>
    public Shot? Update(double deltaSeconds, List<Enemy> enemies)
    {
        cooldown = Math.Max(0, cooldown - deltaSeconds);
        if (cooldown > 0)
        {
            return null;
        }

        List<Enemy> candidates = new List<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsAlive && !enemy.HasReachedBase && CanHit(enemy))
            {
                candidates.Add(enemy);
            }
        }

        Enemy? target = targeting.SelectTarget(candidates, position);
        if (target == null)
        {
            return null;
        }

        Vector2D impact = target.Position;
        attack.Attack(this, target, enemies);
        cooldown = 1 / Level.FireRate;
        return new Shot(position, impact, definition.Color);
    }
}
