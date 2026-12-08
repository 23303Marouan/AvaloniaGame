using MonJeu.Core.Common;
using MonJeu.Core.Map;
using MonJeu.Core.Targeting;

namespace MonJeu.Core.Towers;

/// <summary>
/// Creates towers by combining a definition (from the configuration file)
/// with the attack it names, wrapped in the decorators of its effects.
/// </summary>
public class TowerFactory : ITowerFactory
{
    private readonly Catalog<TowerDefinition> definitions;
    private readonly Catalog<ITowerAttack> attacks;
    private readonly Catalog<IAttackEffect> effects;
    private readonly ITargetingStrategy defaultTargeting;

    /// <exception cref="Data.GameDataException">A tower uses an unknown attack or effect.</exception>
    public TowerFactory(
        Catalog<TowerDefinition> definitions,
        Catalog<ITowerAttack> attacks,
        Catalog<IAttackEffect> effects,
        ITargetingStrategy defaultTargeting)
    {
        this.definitions = definitions;
        this.attacks = attacks;
        this.effects = effects;
        this.defaultTargeting = defaultTargeting;

        // Fails at startup rather than when the player builds the tower.
        foreach (TowerDefinition definition in definitions.All)
        {
            CreateAttack(definition);
        }
    }

    public IReadOnlyList<TowerDefinition> Definitions { get { return definitions.All; } }

    public TowerDefinition GetDefinition(string towerId)
    {
        return definitions.Get(towerId);
    }

    public Tower Create(string towerId, GridPosition cell)
    {
        TowerDefinition definition = definitions.Get(towerId);
        return new Tower(definition, cell, CreateAttack(definition), defaultTargeting);
    }

    /// <summary>The base attack, then one decorator around it for each effect.</summary>
    private ITowerAttack CreateAttack(TowerDefinition definition)
    {
        ITowerAttack attack = attacks.Get(definition.Attack);
        foreach (string effectId in definition.Effects)
        {
            attack = effects.Get(effectId).Decorate(attack);
        }

        return attack;
    }
}
