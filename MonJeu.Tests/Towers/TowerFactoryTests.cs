using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Map;
using MonJeu.Core.Targeting;
using MonJeu.Core.Towers;

namespace MonJeu.Tests.Towers;

public class TowerFactoryTests
{
    private static Catalog<TowerDefinition> Towers(TowerDefinition tower)
    {
        List<TowerDefinition> towers = new List<TowerDefinition>();
        towers.Add(tower);
        return new Catalog<TowerDefinition>(towers, "tower");
    }

    [Fact]
    public void Create_UsesTheDefinitionAndTheDefaultTargeting()
    {
        WeakestTargeting targeting = new WeakestTargeting();
        TowerFactory factory = new TowerFactory(Towers(TestData.Tower("archer")), TestData.Attacks(), TestData.Effects(), targeting);

        Tower tower = factory.Create("archer", new GridPosition(2, 3));

        Assert.Equal("archer", tower.Definition.Id);
        Assert.Equal(new GridPosition(2, 3), tower.Cell);
        Assert.Same(targeting, tower.Targeting);
    }

    [Fact]
    public void Constructor_UnknownAttack_Throws()
    {
        Catalog<TowerDefinition> towers = Towers(TestData.Tower(attack: "laser"));

        Assert.Throws<GameDataException>(() => new TowerFactory(towers, TestData.Attacks(), TestData.Effects(), new FirstTargeting()));
    }

    [Fact]
    public void Constructor_UnknownEffect_Throws()
    {
        List<string> effects = new List<string>();
        effects.Add("poison");
        Catalog<TowerDefinition> towers = Towers(TestData.Tower(effects: effects));

        Assert.Throws<GameDataException>(() => new TowerFactory(towers, TestData.Attacks(), TestData.Effects(), new FirstTargeting()));
    }
}
