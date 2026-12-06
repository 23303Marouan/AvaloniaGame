using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Tests.Enemies;

public class EnemyTests
{
    private static Enemy CreateEnemy(EnemyDefinition definition, double healthMultiplier = 1)
    {
        List<Vector2D> waypoints = new List<Vector2D>();
        waypoints.Add(new Vector2D(0, 0));
        waypoints.Add(new Vector2D(10, 0));
        return new Enemy(definition, new Route(waypoints), false, healthMultiplier);
    }

    private static Dictionary<DamageType, double> HalfPhysical()
    {
        Dictionary<DamageType, double> resistances = new Dictionary<DamageType, double>();
        resistances[DamageType.Physical] = 0.5;
        return resistances;
    }

    [Fact]
    public void Update_MovesAtTheSpeedOfItsType()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(speed: 2));

        enemy.Update(1.5);

        Assert.Equal(new Vector2D(3, 0), enemy.Position);
        Assert.Equal(7, enemy.DistanceToBase, 6);
    }

    [Fact]
    public void TakeDamage_IsReducedByTheResistance()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(health: 100, resistances: HalfPhysical()));

        double dealt = enemy.TakeDamage(40, DamageType.Physical);

        Assert.Equal(20, dealt, 6);
        Assert.Equal(80, enemy.Health, 6);
    }

    [Fact]
    public void TakeDamage_OtherDamageType_IsNotReduced()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(health: 100, resistances: HalfPhysical()));

        enemy.TakeDamage(40, DamageType.Magic);

        Assert.Equal(60, enemy.Health, 6);
    }

    [Fact]
    public void TakeDamage_HealthNeverGoesBelowZero()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(health: 30));

        double dealt = enemy.TakeDamage(100, DamageType.Physical);

        Assert.Equal(30, dealt, 6);
        Assert.False(enemy.IsAlive);
    }

    [Fact]
    public void HealthMultiplier_IncreasesTheHealth()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(health: 100), healthMultiplier: 1.5);

        Assert.Equal(150, enemy.MaxHealth, 6);
        Assert.Equal(150, enemy.Health, 6);
    }

    [Fact]
    public void SlowEffect_ReducesTheSpeedUntilItExpires()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy(speed: 2));
        enemy.ApplyEffect(new SlowEffect(0.5, durationSeconds: 1));

        enemy.Update(1);
        Assert.Equal(1, enemy.Position.X, 6);
        Assert.False(enemy.HasEffect(SlowEffect.EffectId));

        enemy.Update(1);
        Assert.Equal(3, enemy.Position.X, 6);
    }

    [Fact]
    public void ApplyEffect_SameKind_ReplacesTheActiveEffect()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy());

        enemy.ApplyEffect(new SlowEffect(0.5, 1));
        enemy.ApplyEffect(new SlowEffect(0.8, 1));

        Assert.Single(enemy.Effects);
        Assert.Equal(0.8, enemy.SpeedMultiplier, 6);
    }

    [Fact]
    public void Update_WhenDead_DoesNotMove()
    {
        Enemy enemy = CreateEnemy(TestData.Enemy());
        enemy.TakeDamage(1000, DamageType.Physical);

        enemy.Update(1);

        Assert.Equal(new Vector2D(0, 0), enemy.Position);
    }
}
