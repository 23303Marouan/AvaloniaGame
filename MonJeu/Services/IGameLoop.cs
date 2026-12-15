using System;

namespace MonJeu.Services;

/// <summary>
/// Calls <see cref="Tick"/> regularly with the time elapsed since the last call.
/// The view models depend on this interface, not on an Avalonia timer
/// (dependency inversion): the game can be tested without a window.
/// </summary>
public interface IGameLoop
{
    /// <summary>Raised on every frame with the elapsed time in seconds.</summary>
    event Action<double>? Tick;

    void Start();

    void Stop();
}
