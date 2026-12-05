using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class TextMapLoaderTests
{
    private readonly TextMapLoader loader = new TextMapLoader();

    [Fact]
    public void Parse_ReadsDimensionsAndTileTypes()
    {
        const string content = "..~\nS#B\n";

        GameMap map = loader.Parse("small", content);

        Assert.Equal("small", map.Name);
        Assert.Equal(3, map.Width);
        Assert.Equal(2, map.Height);
        Assert.Equal(TileType.Buildable, map[new GridPosition(0, 0)].Type);
        Assert.Equal(TileType.Empty, map[new GridPosition(0, 2)].Type);
        Assert.Equal(TileType.Spawn, map[new GridPosition(1, 0)].Type);
        Assert.Equal(TileType.Path, map[new GridPosition(1, 1)].Type);
        Assert.Equal(TileType.Base, map[new GridPosition(1, 2)].Type);
    }

    [Fact]
    public void Parse_IgnoresCommentsAndBlankLines()
    {
        const string content = "// a comment\n\n...\n   // indented comment\nS#B\n\n";

        GameMap map = loader.Parse("small", content);

        Assert.Equal(2, map.Height);
    }

    [Fact]
    public void Parse_AcceptsWindowsLineEndings()
    {
        const string content = "...\r\nS#B\r\n";

        GameMap map = loader.Parse("small", content);

        Assert.Equal(3, map.Width);
        Assert.Equal(2, map.Height);
    }

    [Fact]
    public void Parse_UnknownSymbol_ThrowsWithLineAndColumn()
    {
        const string content = "...\nS#X\n..B\n";

        MapFormatException exception = Assert.Throws<MapFormatException>(() => loader.Parse("bad", content));

        Assert.Contains("Line 2: column 3", exception.Message);
        Assert.Contains("'X'", exception.Message);
    }

    [Fact]
    public void Parse_RowsWithDifferentLengths_Throws()
    {
        const string content = "....\nS#B\n";

        MapFormatException exception = Assert.Throws<MapFormatException>(() => loader.Parse("bad", content));

        Assert.Contains("Line 2", exception.Message);
    }

    [Fact]
    public void Parse_EmptyContent_Throws()
    {
        Assert.Throws<MapFormatException>(() => loader.Parse("empty", "// only a comment\n"));
    }

    [Fact]
    public void Parse_MissingBase_ThrowsMapFormatException()
    {
        MapFormatException exception = Assert.Throws<MapFormatException>(() => loader.Parse("bad", "S##\n"));

        Assert.Contains("base", exception.Message);
    }

    [Fact]
    public void Parse_WithCustomLegend_UsesItsSymbols()
    {
        TileLegend legend = new TileLegend(new Dictionary<char, TileType>
        {
            ['0'] = TileType.Buildable,
            ['1'] = TileType.Path,
            ['A'] = TileType.Spawn,
            ['Z'] = TileType.Base,
        });
        TextMapLoader loader = new TextMapLoader(legend);

        GameMap map = loader.Parse("custom", "A1Z\n000\n");

        Assert.Equal(new GridPosition(0, 0), map.Spawn);
        Assert.Equal(TileType.Buildable, map[new GridPosition(1, 1)].Type);
    }

    [Fact]
    public void Load_ReadsTheFileAndUsesItsNameAsMapName()
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory();
        string filePath = Path.Combine(directory.FullName, "forest.txt");
        File.WriteAllText(filePath, "S#B\n...\n");

        try
        {
            GameMap map = loader.Load(filePath);

            Assert.Equal("forest", map.Name);
            Assert.Equal(2, map.Height);
        }
        finally
        {
            directory.Delete(true);
        }
    }
}
