using MonJeu.Core.Common;
using MonJeu.Core.Enemies;

namespace MonJeu.Core.Spells;

/// <summary>What a spell can act on when it is cast.</summary>
public class SpellContext
{
    private readonly List<Enemy> enemies;
    private readonly Vector2D? target;

    /// <param name="enemies">All the enemies on the board.</param>
    /// <param name="target">Point chosen by the player (only for the spells that need one).</param>
    public SpellContext(List<Enemy> enemies, Vector2D? target)
    {
        this.enemies = new List<Enemy>(enemies);
        this.target = target;
    }

    public List<Enemy> Enemies { get { return new List<Enemy>(enemies); } }

    public Vector2D? Target { get { return target; } }
}
