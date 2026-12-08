namespace MonJeu.Core.Waves;

/// <summary>An enemy that must appear now (immutable).</summary>
public class SpawnRequest
{
    private readonly string enemyId;
    private readonly double healthMultiplier;

    public SpawnRequest(string enemyId, double healthMultiplier)
    {
        this.enemyId = enemyId;
        this.healthMultiplier = healthMultiplier;
    }

    public string EnemyId { get { return enemyId; } }

    public double HealthMultiplier { get { return healthMultiplier; } }
}
