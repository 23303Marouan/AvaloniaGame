using MonJeu.Core.Common;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;

namespace MonJeu.Tests;

/// <summary>
/// Test helpers: towers, attacks and effects.
/// </summary>
internal static partial class TestData
{
    /// <param name="costs">Cost of each level (default 50, 40, 80); the damage grows with the level.</param>
    public static TowerDefinition Tower(
        string id = "archer",
        string attack = "single",
        double damage = 10,
        double range = 2,
        double fireRate = 1,
        bool canTargetFlying = true,
        Dictionary<string, double>? parameters = null,
        List<string>? effects = null,
        params int[] costs)
    {
        if (costs.Length == 0)
        {
            costs = new int[] { 50, 40, 80 };
        }

        List<TowerLevel> levels = new List<TowerLevel>();
        for (int i = 0; i < costs.Length; i++)
        {
            levels.Add(new TowerLevel(costs[i], damage * (i + 1), range, fireRate));
        }

        return new TowerDefinition(
            id,
            id,
            attack,
            levels,
            effects: effects,
            canTargetFlying: canTargetFlying,
            parameters: parameters);
    }

    public static Catalog<ITowerAttack> Attacks()
    {
        List<ITowerAttack> attacks = new List<ITowerAttack>();
        attacks.Add(new SingleTargetAttack());
        attacks.Add(new SplashAttack());
        return new Catalog<ITowerAttack>(attacks, "attack");
    }

    public static Catalog<IAttackEffect> Effects()
    {
        List<IAttackEffect> effects = new List<IAttackEffect>();
        effects.Add(new SlowAttackEffect());
        effects.Add(new BurnAttackEffect());
        return new Catalog<IAttackEffect>(effects, "effect");
    }

    public static TowerFactory TowerFactory(List<TowerDefinition> towers)
    {
        return new TowerFactory(new Catalog<TowerDefinition>(towers, "tower"), Attacks(), Effects(), new FirstTargeting());
    }
}
