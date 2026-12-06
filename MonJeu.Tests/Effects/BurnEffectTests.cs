using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;

namespace MonJeu.Tests.Effects;

public class BurnEffectTests
{
    [Fact]
    public void Burn_DealsDamageOverTime_ThenExpires()
    {
        Enemy enemy = TestData.EnemyAt(new Vector2D(0, 0), health: 100);
        enemy.ApplyEffect(new BurnEffect(10, 2));

        enemy.Update(1);
        Assert.Equal(90, enemy.Health, 6);

        enemy.Update(5);
        Assert.Equal(80, enemy.Health, 6);
        Assert.Empty(enemy.Effects);
    }
}
