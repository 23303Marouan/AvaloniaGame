using System.Collections.Immutable;

namespace MonJeu.Core.Waves;

/// <summary>
/// Plays the waves one after the other and tells when each enemy must appear.
/// </summary>
public class WaveSpawner
{
    private readonly ImmutableList<WaveDefinition> waves;
    private int currentWaveNumber;
    private int[] spawnedPerGroup;
    private double elapsed;
    private bool isSpawning;

    /// <exception cref="ArgumentException">There is no wave.</exception>
    public WaveSpawner(IReadOnlyList<WaveDefinition> waves)
    {
        if (waves.Count == 0)
        {
            throw new ArgumentException("A level needs at least one wave.", nameof(waves));
        }

        this.waves = waves.ToImmutableList();
        currentWaveNumber = 0;
        spawnedPerGroup = new int[0];
        elapsed = 0;
        isSpawning = false;
    }

    public int TotalWaves { get { return waves.Count; } }

    /// <summary>Number of the current wave, starting at 1 (0 before the first wave).</summary>
    public int CurrentWaveNumber { get { return currentWaveNumber; } }

    /// <summary>The current wave, or null before the first wave.</summary>
    public WaveDefinition? CurrentWave
    {
        get
        {
            if (currentWaveNumber == 0)
            {
                return null;
            }

            return waves[currentWaveNumber - 1];
        }
    }

    public bool HasNextWave { get { return currentWaveNumber < waves.Count; } }

    /// <summary>True while enemies of the current wave still have to appear.</summary>
    public bool IsSpawning { get { return isSpawning; } }

    /// <exception cref="InvalidOperationException">A wave is still spawning or there is no wave left.</exception>
    public void StartNextWave()
    {
        if (isSpawning)
        {
            throw new InvalidOperationException("The current wave is not finished.");
        }

        if (!HasNextWave)
        {
            throw new InvalidOperationException("There is no wave left.");
        }

        currentWaveNumber++;
        spawnedPerGroup = new int[waves[currentWaveNumber - 1].Groups.Count];
        elapsed = 0;
        isSpawning = true;
    }

    /// <summary>Advances the time of the current wave.</summary>
    /// <returns>The enemies to create, in order.</returns>
    public List<SpawnRequest> Update(double deltaSeconds)
    {
        List<SpawnRequest> requests = new List<SpawnRequest>();
        if (!isSpawning)
        {
            return requests;
        }

        elapsed += deltaSeconds;
        WaveDefinition wave = waves[currentWaveNumber - 1];
        bool finished = true;
        for (int i = 0; i < wave.Groups.Count; i++)
        {
            SpawnGroup group = wave.Groups[i];
            while (spawnedPerGroup[i] < group.Count && elapsed >= group.SpawnTime(spawnedPerGroup[i]))
            {
                requests.Add(new SpawnRequest(group.Enemy, wave.HealthMultiplier));
                spawnedPerGroup[i]++;
            }

            if (spawnedPerGroup[i] < group.Count)
            {
                finished = false;
            }
        }

        isSpawning = !finished;
        return requests;
    }
}
