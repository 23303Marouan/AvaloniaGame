namespace MonJeu.Core.Spells;

/// <summary>
/// Abstract base class of the spells: the name and the reload time are
/// common to every spell, the effect is defined by each subclass.
/// By default a spell has no target (redefined by the targeted spells).
/// </summary>
public abstract class Spell : ISpell
{
    private readonly string id;
    private readonly string name;
    private readonly double cooldown;

    public Spell(string id, string name, double cooldown)
    {
        if (cooldown < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cooldown), "The cooldown cannot be negative.");
        }

        this.id = id;
        this.name = name;
        this.cooldown = cooldown;
    }

    public string Id { get { return id; } }

    public string Name { get { return name; } }

    public double Cooldown { get { return cooldown; } }

    public abstract string Description { get; }

    public virtual bool NeedsTarget { get { return false; } }

    public virtual double Radius { get { return 0; } }

    public abstract void Cast(SpellContext context);

    public override string ToString()
    {
        return name;
    }
}
