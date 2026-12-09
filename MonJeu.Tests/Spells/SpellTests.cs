using MonJeu.Core.Common;
using MonJeu.Core.Effects;
using MonJeu.Core.Enemies;
using MonJeu.Core.Spells;

namespace MonJeu.Tests.Spells;

public class SpellTests
{
    private static List<Enemy> List(params Enemy[] enemies)
    {
        return new List<Enemy>(enemies);
    }

    [Fact]
    public void Meteor_DamagesAndBurnsTheEnemiesInItsRadius()
    {
        Enemy hit = TestData.EnemyAt(new Vector2D(1, 1), health: 200);
        Enemy missed = TestData.EnemyAt(new Vector2D(5, 5), health: 200);
        MeteorSpell meteor = new MeteorSpell(50, 1, 10, 3, 25);

        meteor.Cast(new SpellContext(List(hit, missed), new Vector2D(1.5, 1)));

        Assert.Equal(150, hit.Health, 6);
        Assert.True(hit.HasEffect(BurnEffect.EffectId));
        Assert.Equal(200, missed.Health, 6);
    }

    [Fact]
    public void Freeze_SlowsEveryEnemy()
    {
        Enemy first = TestData.EnemyAt(new Vector2D(1, 1));
        Enemy second = TestData.EnemyAt(new Vector2D(9, 9), isFlying: true);

        new FreezeSpell(0.3, 4, 35).Cast(new SpellContext(List(first, second), null));

        Assert.Equal(0.3, first.SpeedMultiplier, 6);
        Assert.Equal(0.3, second.SpeedMultiplier, 6);
    }

    [Fact]
    public void Spells_InheritTheCommonDataOfSpell()
    {
        Spell meteor = new MeteorSpell();
        Spell freeze = new FreezeSpell();

        Assert.Equal("meteor", meteor.Id);
        Assert.True(meteor.NeedsTarget);
        Assert.False(freeze.NeedsTarget);
        Assert.Equal(0, freeze.Radius);
        Assert.Equal(freeze.Name, freeze.ToString());
    }

    [Fact]
    public void SpellSlot_WaitsForTheCooldown()
    {
        SpellSlot slot = new SpellSlot(new FreezeSpell(0.3, 4, 10));
        SpellContext context = new SpellContext(List(), null);

        Assert.True(slot.TryCast(context));
        Assert.False(slot.TryCast(context));

        slot.Update(10);
        Assert.True(slot.IsReady);
        Assert.True(slot.TryCast(context));
    }

    [Fact]
    public void SpellSlot_TargetedSpellWithoutTarget_IsNotCast()
    {
        SpellSlot slot = new SpellSlot(new MeteorSpell());

        Assert.False(slot.TryCast(new SpellContext(List(), null)));
        Assert.True(slot.IsReady);
    }
}
