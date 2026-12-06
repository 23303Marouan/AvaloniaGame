namespace MonJeu.Core.Effects;

/// <summary>
/// Reduces the speed of an enemy for a while.
/// </summary>
public class SlowEffect : TimedEffect
{
    public const string EffectId = "slow";

    private readonly double speedMultiplier;

    /// <param name="speedMultiplier">Remaining part of the speed, between 0 (excluded) and 1.</param>
    public SlowEffect(double speedMultiplier, double durationSeconds) :
        base(durationSeconds)
    {
        if (speedMultiplier <= 0 || speedMultiplier > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(speedMultiplier), "Must be in ]0, 1].");
        }

        this.speedMultiplier = speedMultiplier;
    }

    public override string Id { get { return EffectId; } }

    public override double SpeedMultiplier { get { return speedMultiplier; } }
}
