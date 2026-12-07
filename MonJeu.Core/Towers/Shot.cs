using MonJeu.Core.Common;

namespace MonJeu.Core.Towers;

/// <summary>
/// Visual trace of a shot, kept for a short time so the interface can draw it.
/// It has no effect on the game: the damage is dealt when the tower shoots.
/// </summary>
public class Shot
{
    public const double LifetimeSeconds = 0.15;

    private readonly Vector2D from;
    private readonly Vector2D to;
    private readonly string color;
    private double remainingSeconds;

    public Shot(Vector2D from, Vector2D to, string color)
    {
        this.from = from;
        this.to = to;
        this.color = color;
        remainingSeconds = LifetimeSeconds;
    }

    public Vector2D From { get { return from; } }

    public Vector2D To { get { return to; } }

    public string Color { get { return color; } }

    public double RemainingSeconds { get { return remainingSeconds; } }

    public bool IsExpired { get { return remainingSeconds <= 0; } }

    public void Update(double deltaSeconds)
    {
        remainingSeconds -= deltaSeconds;
    }
}
