using MonJeu.Core.Common;

namespace MonJeu.Core.Spells;

/// <summary>
/// A power the player can use during the game (extra feature).
/// New spells only need a new class.
/// </summary>
public interface ISpell : IIdentifiable
{
    string Name { get; }

    string Description { get; }

    /// <summary>Seconds to wait before the spell can be cast again.</summary>
    double Cooldown { get; }

    /// <summary>True when the player must choose a point on the map.</summary>
    bool NeedsTarget { get; }

    /// <summary>Radius of the area hit around the target point, in tiles (0 when the spell has no target).</summary>
    double Radius { get; }

    void Cast(SpellContext context);
}
