using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;

namespace MonJeu.Tests.Towers;

public class TowerTests
{
    // The tower is on the tile (0, 0): its center is (0.5, 0.5).
    private static Tower CreateTower(TowerDefinition definition)
    {
        return new Tower(definition, new GridPosition(0, 0), TestData.Attacks().Get(definition.Attack), new FirstTargeting());
    }

    private static List<Enemy> Enemies(params Enemy[] enemies)
    {
        return new List<Enemy>(enemies);
    }

    [Fact]
    public void Update_ShootsTheEnemyInRange()
    {
        Tower tower = CreateTower(TestData.Tower(damage: 10, range: 2));
        Enemy enemy = TestData.EnemyAt(new Vector2D(1.5, 0.5), health: 100);

        Shot? shot = tower.Update(0.1, Enemies(enemy));

        Assert.NotNull(shot);
        Assert.Equal(90, enemy.Health, 6);
    }

    [Fact]
    public void Update_IgnoresTheEnemiesOutOfRange()
    {
        Tower tower = CreateTower(TestData.Tower(range: 2));
        Enemy enemy = TestData.EnemyAt(new Vector2D(5, 0.5));

        Assert.Null(tower.Update(0.1, Enemies(enemy)));
        Assert.Equal(100, enemy.Health, 6);
    }

    [Fact]
    public void Update_WaitsForTheReload()
    {
        Tower tower = CreateTower(TestData.Tower(damage: 10, fireRate: 2));
        Enemy enemy = TestData.EnemyAt(new Vector2D(1, 0.5), health: 100);

        tower.Update(0.1, Enemies(enemy));
        tower.Update(0.1, Enemies(enemy));
        Assert.Equal(90, enemy.Health, 6);

        tower.Update(0.4, Enemies(enemy));
        Assert.Equal(80, enemy.Health, 6);
    }

    [Fact]
    public void GroundTower_CannotHitFlyingEnemies()
    {
        Tower tower = CreateTower(TestData.Tower(canTargetFlying: false));
        Enemy bird = TestData.EnemyAt(new Vector2D(1, 0.5), isFlying: true);

        Assert.Null(tower.Update(0.1, Enemies(bird)));
    }

    [Fact]
    public void Targeting_CanBeChangedDuringTheGame()
    {
        Tower tower = CreateTower(TestData.Tower(range: 5));
        Enemy near = TestData.EnemyAt(new Vector2D(1, 0.5), routeLength: 10);
        Enemy advanced = TestData.EnemyAt(new Vector2D(3, 0.5), routeLength: 1);

        tower.Targeting = new NearestTargeting();
        tower.Update(0.1, Enemies(near, advanced));

        Assert.True(near.Health < 100);
        Assert.Equal(100, advanced.Health, 6);
    }

    [Fact]
    public void Upgrade_ImprovesTheStatsAndTheInvestment()
    {
        Tower tower = CreateTower(TestData.Tower(damage: 10, costs: [50, 40, 80]));

        Assert.Equal(40, tower.UpgradeCost);
        tower.Upgrade();

        Assert.Equal(2, tower.LevelNumber);
        Assert.Equal(20, tower.Level.Damage, 6);
        Assert.Equal(90, tower.TotalInvested);
        Assert.Equal(63, tower.SellValue);
    }

    [Fact]
    public void Upgrade_AtTheLastLevel_Throws()
    {
        Tower tower = CreateTower(TestData.Tower(costs: [50, 40]));
        tower.Upgrade();

        Assert.False(tower.CanUpgrade);
        Assert.Equal(0, tower.UpgradeCost);
        Assert.Throws<InvalidOperationException>(tower.Upgrade);
    }

    [Fact]
    public void SplashAttack_DamagesTheEnemiesAroundTheTarget()
    {
        Tower tower = CreateTower(TestData.Tower(attack: "splash", damage: 10, range: 5,
            parameters: new Dictionary<string, double> { { SplashAttack.RadiusParameter, 1 } }));
        Enemy target = TestData.EnemyAt(new Vector2D(2, 0.5), routeLength: 1);
        Enemy close = TestData.EnemyAt(new Vector2D(2.5, 0.5), routeLength: 5);
        Enemy far = TestData.EnemyAt(new Vector2D(4.5, 0.5), routeLength: 5);

        tower.Update(0.1, Enemies(target, close, far));

        Assert.Equal(90, target.Health, 6);
        Assert.Equal(90, close.Health, 6);
        Assert.Equal(100, far.Health, 6);
    }

    [Fact]
    public void SlowDecorator_AddsASlowToTheWrappedAttack()
    {
        Dictionary<string, double> parameters = new Dictionary<string, double>()
        {
            [SlowAttackDecorator.FactorParameter] = 0.4,
            [SlowAttackDecorator.DurationParameter] = 2
        };
        TowerDefinition definition = TestData.Tower(damage: 5, parameters: parameters);
        Tower tower = new Tower(definition, new GridPosition(0, 0),
            new SlowAttackDecorator(new SingleTargetAttack()), new FirstTargeting());
        Enemy enemy = TestData.EnemyAt(new Vector2D(1, 0.5));

        tower.Update(0.1, Enemies(enemy));

        Assert.Equal(95, enemy.Health, 6);
        Assert.True(enemy.HasEffect(SlowEffect.EffectId));
        Assert.Equal(0.4, enemy.SpeedMultiplier, 6);
    }

    [Fact]
    public void Decorators_CanBeStacked()
    {
        ITowerAttack attack = new BurnAttackDecorator(new SlowAttackDecorator(new SingleTargetAttack()));
        Tower tower = new Tower(TestData.Tower(damage: 5), new GridPosition(0, 0), attack, new FirstTargeting());
        Enemy enemy = TestData.EnemyAt(new Vector2D(1, 0.5));

        tower.Update(0.1, Enemies(enemy));

        Assert.Equal("single", attack.Id);
        Assert.True(enemy.HasEffect(SlowEffect.EffectId));
        Assert.True(enemy.HasEffect(BurnEffect.EffectId));
    }

    [Fact]
    public void Factory_WrapsTheAttackInTheEffectsOfTheDefinition()
    {
        List<string> effects = new List<string>();
        effects.Add("slow");
        List<TowerDefinition> towers = new List<TowerDefinition>();
        towers.Add(TestData.Tower("frost", effects: effects));
        Tower tower = TestData.TowerFactory(towers).Create("frost", new GridPosition(0, 0));
        Enemy enemy = TestData.EnemyAt(new Vector2D(1, 0.5));

        tower.Update(0.1, Enemies(enemy));

        Assert.True(enemy.HasEffect(SlowEffect.EffectId));
    }
}
