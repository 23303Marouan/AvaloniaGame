namespace MonJeu.Core.Waves;

/// <summary>
/// A group of identical enemies in a wave (immutable).
/// </summary>
public class SpawnGroup
{
    private readonly string enemy;
    private readonly int count;
    private readonly double interval;
    private readonly double delay;

    /// <param name="enemy">Identifier of the enemy type.</param>
    /// <param name="interval">Seconds between two enemies of the group.</param>
    /// <param name="delay">Seconds after the start of the wave before the first enemy.</param>
    public SpawnGroup(string enemy, int count = 1, double interval = 1, double delay = 0)
    {
        this.enemy = enemy;
        this.count = count;
        this.interval = interval;
        this.delay = delay;
    }

    public string Enemy { get { return enemy; } }

    public int Count { get { return count; } }

    public double Interval { get { return interval; } }

    public double Delay { get { return delay; } }

    /// <summary>Time, from the start of the wave, at which the enemy number <paramref name="index"/> appears.</summary>
    public double SpawnTime(int index)
    {
        return delay + index * interval;
    }
}
