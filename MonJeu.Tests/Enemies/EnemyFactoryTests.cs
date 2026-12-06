using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Enemies;
using MonJeu.Core.Map;

namespace MonJeu.Tests.Enemies;

public class EnemyFactoryTests
{
    private static EnemyFactory CreateFactory(GameMap map)
    {
        List<EnemyDefinition> enemies = new List<EnemyDefinition>();
        enemies.Add(TestData.Enemy("grunt"));
        enemies.Add(TestData.Enemy("bird", movement: "flying"));
        return new EnemyFactory(new Catalog<EnemyDefinition>(enemies, "enemy"), TestData.Movements(), map);
    }

    [Fact]
    public void GroundEnemy_FollowsThePath()
    {
        GameMap map = new TextMapLoader().Parse("turn", "S#.\n.#.\n.#B\n");
        Enemy enemy = CreateFactory(map).Create("grunt", 1);

        Assert.False(enemy.IsFlying);
        Assert.Equal(new Vector2D(0.5, 0.5), enemy.Position);
        Assert.Equal(4, enemy.DistanceToBase, 6);
    }

    [Fact]
    public void FlyingEnemy_GoesStraightToTheBase()
    {
        GameMap map = new TextMapLoader().Parse("turn", "S#.\n.#.\n.#B\n");
        Enemy enemy = CreateFactory(map).Create("bird", 1);

        Assert.True(enemy.IsFlying);
        Assert.Equal(Math.Sqrt(8), enemy.DistanceToBase, 6);
    }

    [Fact]
    public void HealthMultiplier_IsAppliedToTheMaximumHealth()
    {
        Enemy enemy = CreateFactory(TestData.StraightMap()).Create("grunt", 1.5);

        Assert.Equal(150, enemy.MaxHealth, 6);
    }

    [Fact]
    public void UnknownEnemy_Throws()
    {
        EnemyFactory factory = CreateFactory(TestData.StraightMap());

        Assert.Throws<GameDataException>(() => factory.Create("dragon", 1));
    }
}
