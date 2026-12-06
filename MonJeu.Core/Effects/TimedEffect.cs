using MonJeu.Core.Enemies;

namespace MonJeu.Core.Effects;

/// <summary>
/// Abstract base class for the effects that last a fixed time.
/// The common part (the timer) is written once here; the subclasses
/// only give their identifier and redefine what the effect does.
/// </summary>
public abstract class TimedEffect : IStatusEffect
{
    private double remainingSeconds;

    public TimedEffect(double durationSeconds)
    {
        if (durationSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds), "The duration must be positive.");
        }

        remainingSeconds = durationSeconds;
    }

    public abstract string Id { get; }

    /// <summary>No speed change by default; redefined by the slowing effects.</summary>
    public virtual double SpeedMultiplier { get { return 1; } }

    public double RemainingSeconds { get { return remainingSeconds; } }

    public bool IsExpired { get { return remainingSeconds <= 0; } }

    public void Update(Enemy enemy, double deltaSeconds)
    {
        double activeSeconds = Math.Min(deltaSeconds, remainingSeconds);
        remainingSeconds -= deltaSeconds;
        Apply(enemy, activeSeconds);
    }

    /// <summary>Applies the effect for <paramref name="activeSeconds"/> seconds. Does nothing by default.</summary>
    public virtual void Apply(Enemy enemy, double activeSeconds)
    {
    }
}
