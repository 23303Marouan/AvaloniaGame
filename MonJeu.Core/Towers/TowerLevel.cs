namespace MonJeu.Core.Towers;

/// <summary>
/// Statistics of a tower at one level (immutable).
/// </summary>
public class TowerLevel
{
    private readonly int cost;
    private readonly double damage;
    private readonly double range;
    private readonly double fireRate;

    /// <param name="cost">Price to build the tower (first level) or to upgrade it to this level.</param>
    /// <param name="range">Range in tiles, from the center of the tower.</param>
    /// <param name="fireRate">Number of shots per second.</param>
    public TowerLevel(int cost, double damage, double range, double fireRate)
    {
        this.cost = cost;
        this.damage = damage;
        this.range = range;
        this.fireRate = fireRate;
    }

    public int Cost { get { return cost; } }

    public double Damage { get { return damage; } }

    public double Range { get { return range; } }

    public double FireRate { get { return fireRate; } }
}
