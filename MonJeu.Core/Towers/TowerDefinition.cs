using System.Collections.Immutable;
using MonJeu.Core.Common;

namespace MonJeu.Core.Towers;

/// <summary>
/// Characteristics of a tower type, read from the towers configuration file.
/// Immutable: the collections received are copied into immutable collections.
/// </summary>
public class TowerDefinition : IIdentifiable
{
    private readonly string id;
    private readonly string name;
    private readonly string description;
    private readonly string attack;
    private readonly ImmutableList<string> effects;
    private readonly DamageType damageType;
    private readonly bool canTargetFlying;
    private readonly ImmutableList<TowerLevel> levels;
    private readonly ImmutableDictionary<string, double> parameters;
    private readonly string color;

    /// <param name="attack">Identifier of the attack behavior ("single" or "splash").</param>
    /// <param name="effects">Identifiers of the effects added to the attack (for example "slow").</param>
    /// <param name="canTargetFlying">False when the tower cannot shoot at flying enemies.</param>
    /// <param name="levels">Levels of the tower; the first one is the level after construction.</param>
    /// <param name="parameters">Extra values used by the attack and its effects (for example "splashRadius").</param>
    /// <param name="color">Display color (for example "#8E5B3A").</param>
    /// <exception cref="ArgumentException">There is no level.</exception>
    public TowerDefinition(
        string id,
        string name,
        string attack,
        IReadOnlyList<TowerLevel> levels,
        string description = "",
        IReadOnlyList<string>? effects = null,
        DamageType damageType = DamageType.Physical,
        bool canTargetFlying = true,
        IReadOnlyDictionary<string, double>? parameters = null,
        string color = "#FFFFFF")
    {
        if (levels.Count == 0)
        {
            throw new ArgumentException(String.Format("The tower '{0}' needs at least one level.", id), nameof(levels));
        }

        this.id = id;
        this.name = name;
        this.description = description;
        this.attack = attack;
        this.effects = effects == null ? ImmutableList<string>.Empty : effects.ToImmutableList();
        this.damageType = damageType;
        this.canTargetFlying = canTargetFlying;
        this.levels = levels.ToImmutableList();
        this.parameters = parameters == null
            ? ImmutableDictionary<string, double>.Empty
            : parameters.ToImmutableDictionary();
        this.color = color;
    }

    public string Id { get { return id; } }

    public string Name { get { return name; } }

    public string Description { get { return description; } }

    public string Attack { get { return attack; } }

    public IReadOnlyList<string> Effects { get { return effects; } }

    public DamageType DamageType { get { return damageType; } }

    public bool CanTargetFlying { get { return canTargetFlying; } }

    public IReadOnlyList<TowerLevel> Levels { get { return levels; } }

    public IReadOnlyDictionary<string, double> Parameters { get { return parameters; } }

    public string Color { get { return color; } }

    public int BuildCost { get { return levels[0].Cost; } }

    public double GetParameter(string parameterName, double defaultValue)
    {
        double value;
        if (parameters.TryGetValue(parameterName, out value))
        {
            return value;
        }

        return defaultValue;
    }

    public override string ToString()
    {
        return String.Format("{0} ({1} or)", name, BuildCost);
    }
}
