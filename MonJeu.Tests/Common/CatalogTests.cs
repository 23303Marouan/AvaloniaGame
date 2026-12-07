using MonJeu.Core.Common;
using MonJeu.Core.Data;
using MonJeu.Core.Targeting;

namespace MonJeu.Tests.Common;

public class CatalogTests
{
    private static List<ITargetingStrategy> Strategies(params ITargetingStrategy[] strategies)
    {
        return new List<ITargetingStrategy>(strategies);
    }

    [Fact]
    public void Get_IgnoresCase()
    {
        Catalog<ITargetingStrategy> catalog = new Catalog<ITargetingStrategy>(Strategies(new FirstTargeting(), new NearestTargeting()), "targeting");

        Assert.IsType<NearestTargeting>(catalog.Get("NEAREST"));
    }

    [Fact]
    public void Get_UnknownId_ThrowsWithTheKnownValues()
    {
        Catalog<ITargetingStrategy> catalog = new Catalog<ITargetingStrategy>(Strategies(new FirstTargeting()), "targeting");

        GameDataException exception = Assert.Throws<GameDataException>(() => catalog.Get("random"));

        Assert.Contains("random", exception.Message);
        Assert.Contains("first", exception.Message);
    }

    [Fact]
    public void Constructor_DuplicateId_Throws()
    {
        Assert.Throws<GameDataException>(() =>
            new Catalog<ITargetingStrategy>(Strategies(new FirstTargeting(), new FirstTargeting()), "targeting"));
    }

    [Fact]
    public void All_KeepsTheOrder()
    {
        Catalog<ITargetingStrategy> catalog = new Catalog<ITargetingStrategy>(Strategies(new WeakestTargeting(), new FirstTargeting()), "targeting");

        Assert.Equal(2, catalog.All.Count);
        Assert.Equal("weakest", catalog.All[0].Id);
        Assert.Equal("first", catalog.All[1].Id);
    }
}
