using System;
using System.Diagnostics;
using Avalonia.Threading;

namespace MonJeu.Services;

/// <summary>
/// Game loop based on a <see cref="DispatcherTimer"/> (about 60 updates per second).
/// The elapsed time is measured, so the game speed does not depend on the frame rate.
/// </summary>
public class DispatcherGameLoop : IGameLoop
{
    /// <summary>Longest step given to the game, to avoid big jumps after a freeze.</summary>
    private const double MaxDeltaSeconds = 0.1;

    private readonly DispatcherTimer timer;
    private readonly Stopwatch stopwatch;

    public DispatcherGameLoop()
    {
        stopwatch = new Stopwatch();
        timer = new DispatcherTimer(TimeSpan.FromMilliseconds(16), DispatcherPriority.Render, OnTimerTick);
        timer.Stop();
    }

    public event Action<double>? Tick;

    public void Start()
    {
        stopwatch.Restart();
        timer.Start();
    }

    public void Stop()
    {
        timer.Stop();
        stopwatch.Stop();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        double elapsed = stopwatch.Elapsed.TotalSeconds;
        stopwatch.Restart();
        Tick?.Invoke(Math.Min(elapsed, MaxDeltaSeconds));
    }
}
