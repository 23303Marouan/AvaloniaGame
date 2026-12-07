using MonJeu.Core.Common;
using MonJeu.Core.Enemies;
using MonJeu.Core.Targeting;

namespace MonJeu.Tests.Targeting;

public class TargetingStrategyTests
{
    private static readonly Vector2D TowerPosition = new Vector2D(0, 0);

    // Close to the tower, far from the base, full health.
    private readonly Enemy near = TestData.EnemyAt(new Vector2D(1, 0), health: 100, routeLength: 10);

    // Far from the tower, close to the base, little health.
    private readonly Enemy advanced = TestData.EnemyAt(new Vector2D(3, 0), health: 20, routeLength: 2);

    // In the middle, a lot of health.
    private readonly Enemy strong = TestData.EnemyAt(new Vector2D(2, 0), health: 300, routeLength: 5);

    private List<Enemy> All()
    {
        List<Enemy> enemies = new List<Enemy>();
        enemies.Add(near);
        enemies.Add(advanced);
        enemies.Add(strong);
        return enemies;
    }

    [Fact]
    public void First_ChoosesTheEnemyClosestToTheBase()
    {
        Assert.Same(advanced, new FirstTargeting().SelectTarget(All(), TowerPosition));
    }

    [Fact]
    public void Nearest_ChoosesTheEnemyClosestToTheTower()
    {
        Assert.Same(near, new NearestTargeting().SelectTarget(All(), TowerPosition));
    }

    [Fact]
    public void Weakest_ChoosesTheEnemyWithLeastHealth()
    {
        Assert.Same(advanced, new WeakestTargeting().SelectTarget(All(), TowerPosition));
    }

    [Fact]
    public void Strongest_ChoosesTheEnemyWithMostHealth()
    {
        Assert.Same(strong, new StrongestTargeting().SelectTarget(All(), TowerPosition));
    }

    [Theory]
    [InlineData("first")]
    [InlineData("nearest")]
    [InlineData("weakest")]
    [InlineData("strongest")]
    public void NoCandidate_ReturnsNull(string id)
    {
        List<ITargetingStrategy> list =
        [
            new FirstTargeting(),
            new NearestTargeting(),
            new WeakestTargeting(),
            new StrongestTargeting(),
        ];
        Catalog<ITargetingStrategy> strategies = new Catalog<ITargetingStrategy>(list, "targeting");

        Assert.Null(strategies.Get(id).SelectTarget(new List<Enemy>(), TowerPosition));
    }
}
