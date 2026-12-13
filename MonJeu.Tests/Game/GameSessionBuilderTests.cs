using MonJeu.Core.Game;
using MonJeu.Core.Spells;
using MonJeu.Core.Towers;

namespace MonJeu.Tests.Game;

public class GameSessionBuilderTests
{
    [Fact]
    public void Build_WithEveryPiece_CreatesTheSession()
    {
        List<ISpell> spells = new List<ISpell>();
        spells.Add(new MeteorSpell());
        spells.Add(new FreezeSpell());

        GameSession session = TestData.Session(gold: 42, baseHealth: 3, spells: spells);

        Assert.Equal("test", session.LevelName);
        Assert.Equal(42, session.Gold);
        Assert.Equal(3, session.BaseHealth);
        Assert.Equal(2, session.Spells.Count);
    }

    [Fact]
    public void Build_WithoutMap_Throws()
    {
        GameSessionBuilder builder = new GameSessionBuilder().AddWave(TestData.Wave());

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Build_WithoutWave_Throws()
    {
        GameSessionBuilder builder = new GameSessionBuilder()
            .WithMap(TestData.StraightMap())
            .WithTowerFactory(TestData.TowerFactory(new List<TowerDefinition> { TestData.Tower() }));

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void EachStep_ReturnsTheSameBuilder()
    {
        GameSessionBuilder builder = new GameSessionBuilder();

        Assert.Same(builder, builder.WithStartingGold(10));
        Assert.Same(builder, builder.WithBaseHealth(5));
        Assert.Same(builder, builder.WithLevelName("x"));
    }
}
