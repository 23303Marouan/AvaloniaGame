using System.Collections.Immutable;
using MonJeu.Core.Common;

namespace MonJeu.Core.Enemies;

/// <summary>
/// Characteristics of an enemy type, read from the enemies configuration file.
/// Immutable: the JSON reader calls the constructor, then nothing can change.
/// </summary>
public class EnemyDefinition : IIdentifiable
{
    private readonly string id;
    private readonly string name;
    private readonly double maxHealth;
    private readonly double speed;
    private readonly int reward;
    private readonly int baseDamage;
    private readonly string movement;
    private readonly ImmutableDictionary<DamageType, double> resistances;
    private readonly string color;
    private readonly double size;

    /// <param name="speed">Speed in tiles per second.</param>
    /// <param name="reward">Gold earned when the enemy is killed.</param>
    /// <param name="baseDamage">Damage dealt to the base when the enemy reaches it.</param>
    /// <param name="movement">Identifier of the movement strategy ("ground" or "flying").</param>
    /// <param name="resistances">Part of the damage blocked for each type, between 0 (none) and 1 (immune).</param>
    /// <param name="color">Display color (for example "#E67E22").</param>
    /// <param name="size">Display size, as a fraction of a tile.</param>
    public EnemyDefinition(
        string id,
        string name,
        double maxHealth,
        double speed,
        int reward,
        int baseDamage = 1,
        string movement = "ground",
        IReadOnlyDictionary<DamageType, double>? resistances = null,
        string color = "#FFFFFF",
        double size = 0.5)
    {
        this.id = id;
        this.name = name;
        this.maxHealth = maxHealth;
        this.speed = speed;
        this.reward = reward;
        this.baseDamage = baseDamage;
        this.movement = movement;
        // Immutable copy: the dictionary given cannot change this definition later.
        this.resistances = resistances == null
            ? ImmutableDictionary<DamageType, double>.Empty
            : resistances.ToImmutableDictionary();
        this.color = color;
        this.size = size;
    }

    public string Id { get { return id; } }

    public string Name { get { return name; } }

    public double MaxHealth { get { return maxHealth; } }

    public double Speed { get { return speed; } }

    public int Reward { get { return reward; } }

    public int BaseDamage { get { return baseDamage; } }

    public string Movement { get { return movement; } }

    public IReadOnlyDictionary<DamageType, double> Resistances { get { return resistances; } }

    public string Color { get { return color; } }

    public double Size { get { return size; } }

    public double GetResistance(DamageType type)
    {
        double value;
        if (resistances.TryGetValue(type, out value))
        {
            return value;
        }

        return 0;
    }

    public override string ToString()
    {
        return String.Format("{0} ({1} PV)", name, maxHealth);
    }
}
