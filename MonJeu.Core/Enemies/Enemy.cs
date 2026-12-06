using MonJeu.Core.Common;
using MonJeu.Core.Effects;

namespace MonJeu.Core.Enemies;

/// <summary>
/// An enemy on the board. It is built by composition: its characteristics
/// (definition), its route and its status effects are separate objects.
/// </summary>
public class Enemy
{
    /// <summary>The speed of an enemy never goes below this part of its normal speed.</summary>
    public const double MinimumSpeedMultiplier = 0.1;

    private readonly EnemyDefinition definition;
    private readonly Route route;
    private readonly bool isFlying;
    private readonly double maxHealth;
    private readonly List<IStatusEffect> effects;
    private double health;

    /// <param name="definition">Characteristics of the enemy type.</param>
    /// <param name="route">Route from the spawn to the base.</param>
    /// <param name="isFlying">True when the enemy flies over the map.</param>
    /// <param name="healthMultiplier">Factor applied to the health (harder waves).</param>
    public Enemy(EnemyDefinition definition, Route route, bool isFlying, double healthMultiplier)
    {
        if (healthMultiplier <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(healthMultiplier), "The multiplier must be positive.");
        }

        this.definition = definition;
        this.route = route;
        this.isFlying = isFlying;
        maxHealth = definition.MaxHealth * healthMultiplier;
        health = maxHealth;
        effects = new List<IStatusEffect>();
    }

    public Enemy(EnemyDefinition definition, Route route, bool isFlying) :
        this(definition, route, isFlying, 1)
    {
    }

    public EnemyDefinition Definition { get { return definition; } }

    public bool IsFlying { get { return isFlying; } }

    public double MaxHealth { get { return maxHealth; } }

    public double Health { get { return health; } }

    public bool IsAlive { get { return health > 0; } }

    public bool HasReachedBase { get { return route.IsFinished; } }

    public Vector2D Position { get { return route.Position; } }

    /// <summary>Distance left before the base: the smallest value is the most advanced enemy.</summary>
    public double DistanceToBase { get { return route.RemainingDistance; } }

    /// <summary>A copy of the active effects (the list itself stays private).</summary>
    public List<IStatusEffect> Effects
    {
        get { return new List<IStatusEffect>(effects); }
    }

    /// <summary>Product of the speed multipliers of the active effects.</summary>
    public double SpeedMultiplier
    {
        get
        {
            double product = 1;
            foreach (IStatusEffect effect in effects)
            {
                product *= effect.SpeedMultiplier;
            }

            return Math.Max(MinimumSpeedMultiplier, product);
        }
    }

    public bool HasEffect(string effectId)
    {
        foreach (IStatusEffect effect in effects)
        {
            if (effect.Id == effectId)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Deals damage, reduced by the resistance of the enemy.</summary>
    /// <returns>The damage actually dealt.</returns>
    public double TakeDamage(double amount, DamageType type)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The damage cannot be negative.");
        }

        if (!IsAlive)
        {
            return 0;
        }

        double resistance = Math.Clamp(definition.GetResistance(type), 0, 1);
        double damage = Math.Min(health, amount * (1 - resistance));
        health -= damage;
        return damage;
    }

    /// <summary>Adds an effect, replacing the active effect with the same identifier.</summary>
    public void ApplyEffect(IStatusEffect effect)
    {
        effects.RemoveAll(active => active.Id == effect.Id);
        effects.Add(effect);
    }

    /// <summary>Updates the effects, then moves the enemy along its route.</summary>
    public void Update(double deltaSeconds)
    {
        if (!IsAlive || HasReachedBase)
        {
            return;
        }

        // The effects active at the start of the update apply to the whole update.
        double speedMultiplier = SpeedMultiplier;
        foreach (IStatusEffect effect in Effects)
        {
            effect.Update(this, deltaSeconds);
        }

        effects.RemoveAll(effect => effect.IsExpired);
        if (IsAlive)
        {
            route.Advance(definition.Speed * speedMultiplier * deltaSeconds);
        }
    }
}
