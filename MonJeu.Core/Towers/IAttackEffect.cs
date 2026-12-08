using MonJeu.Core.Common;

namespace MonJeu.Core.Towers;

/// <summary>
/// An effect a tower can add to its attack, named in the towers file
/// (for example <c>"effects": ["slow"]</c>). It wraps the attack in
/// the matching decorator. A new effect only needs a new class
/// registered in the catalog: the existing code does not change.
/// </summary>
public interface IAttackEffect : IIdentifiable
{
    ITowerAttack Decorate(ITowerAttack attack);
}
