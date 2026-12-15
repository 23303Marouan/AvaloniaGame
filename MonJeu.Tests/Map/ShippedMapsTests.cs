using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

/// <summary>
/// Checks that every map file shipped with the game (MonJeu/Data/Maps)
/// can be loaded and has a path from the spawn to the base.
/// </summary>
public class ShippedMapsTests
{
    private static readonly string MapsDirectory = Path.Combine(AppContext.BaseDirectory, "Data", "Maps");

    public static TheoryData<string> MapFiles()
    {
        TheoryData<string> data = new TheoryData<string>();
        foreach (string file in Directory.EnumerateFiles(MapsDirectory, "*.txt"))
        {
            data.Add(Path.GetFileName(file));
        }

        return data;
    }

    [Fact]
    public void AtLeastOneMapIsShipped()
    {
        Assert.NotEmpty(Directory.EnumerateFiles(MapsDirectory, "*.txt"));
    }

    [Theory]
    [MemberData(nameof(MapFiles))]
    public void ShippedMap_IsValidAndHasAPath(string fileName)
    {
        GameMap map = new TextMapLoader().Load(Path.Combine(MapsDirectory, fileName));

        List<GridPosition> path = new BreadthFirstPathFinder().FindPath(map);

        Assert.Equal(map.Spawn, path[0]);
        Assert.Equal(map.Base, path[^1]);
    }
}
