using MonJeu.Core.Map;

namespace MonJeu.Tests.Map;

public class TextMapLoaderTests
{
    private readonly TextMapLoader _loader = new();

    [Fact]
    public void Parse_ReadsDimensionsAndTileTypes()
    {
        const string content = "..~\nS#B\n";

        var map = _loader.Parse("small", content);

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

        var map = _loader.Parse("small", content);

        Assert.Equal(2, map.Height);
    }

    [Fact]
    public void Parse_AcceptsWindowsLineEndings()
    {
        const string content = "...\r\nS#B\r\n";

        var map = _loader.Parse("small", content);

        Assert.Equal(3, map.Width);
        Assert.Equal(2, map.Height);
    }

    [Fact]
    public void Parse_UnknownSymbol_ThrowsWithLineAndColumn()
    {
        const string content = "...\nS#X\n..B\n";

        var exception = Assert.Throws<MapFormatException>(() => _loader.Parse("bad", content));

        Assert.Contains("Line 2, column 3", exception.Message);
        Assert.Contains("'X'", exception.Message);
    }

    [Fact]
    public void Parse_RowsWithDifferentLengths_Throws()
    {
        const string content = "....\nS#B\n";

        var exception = Assert.Throws<MapFormatException>(() => _loader.Parse("bad", content));

        Assert.Contains("Line 2", exception.Message);
    }

    [Fact]
    public void Parse_EmptyContent_Throws()
    {
        Assert.Throws<MapFormatException>(() => _loader.Parse("empty", "// only a comment\n"));
    }

    [Fact]
    public void Parse_MissingBase_ThrowsMapFormatException()
    {
        var exception = Assert.Throws<MapFormatException>(() => _loader.Parse("bad", "S##\n"));

        Assert.Contains("base", exception.Message);
    }

    [Fact]
    public void Parse_WithCustomLegend_UsesItsSymbols()
    {
        var legend = new TileLegend(new Dictionary<char, TileType>
        {
            ['0'] = TileType.Buildable,
            ['1'] = TileType.Path,
            ['A'] = TileType.Spawn,
            ['Z'] = TileType.Base,
        });
        var loader = new TextMapLoader(legend);

        var map = loader.Parse("custom", "A1Z\n000\n");

        Assert.Equal(new GridPosition(0, 0), map.Spawn);
        Assert.Equal(TileType.Buildable, map[new GridPosition(1, 1)].Type);
    }

    [Fact]
    public void Load_ReadsTheFileAndUsesItsNameAsMapName()
    {
        var directory = Directory.CreateTempSubdirectory();
        var filePath = Path.Combine(directory.FullName, "forest.txt");
        File.WriteAllText(filePath, "S#B\n...\n");

        try
        {
            var map = _loader.Load(filePath);

            Assert.Equal("forest", map.Name);
            Assert.Equal(2, map.Height);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
