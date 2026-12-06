using System.Collections.Immutable;
using MonJeu.Core.Data;

namespace MonJeu.Core.Common;

/// <summary>
/// Read-only collection of items found by their identifier (generic type
/// with a constraint). It registers the available types (enemies, towers,
/// attacks, movements…): adding a new type only means adding an item.
/// </summary>
public class Catalog<T> where T : IIdentifiable
{
    private readonly Dictionary<string, T> items;
    private readonly ImmutableList<T> ordered;
    private readonly string kind;

    /// <param name="items">The items, in display order.</param>
    /// <param name="kind">Name of the item kind, used in error messages (e.g. "enemy").</param>
    /// <exception cref="GameDataException">An item has no identifier or two items have the same one.</exception>
    public Catalog(IEnumerable<T> items, string kind)
    {
        this.items = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
        this.kind = kind;

        List<T> list = new List<T>();
        foreach (T item in items)
        {
            if (String.IsNullOrWhiteSpace(item.Id))
            {
                throw new GameDataException(String.Format("A {0} has no identifier.", kind));
            }

            if (!this.items.TryAdd(item.Id, item))
            {
                throw new GameDataException(String.Format("The {0} identifier '{1}' is used twice.", kind, item.Id));
            }

            list.Add(item);
        }

        ordered = list.ToImmutableList();
    }

    /// <summary>All the items, in the order they were given (immutable, so it can be shared).</summary>
    public IReadOnlyList<T> All { get { return ordered; } }

    public bool Contains(string id)
    {
        return items.ContainsKey(id);
    }

    /// <exception cref="GameDataException">No item has this identifier.</exception>
    public T Get(string id)
    {
        T? item;
        if (!items.TryGetValue(id, out item))
        {
            throw new GameDataException(String.Format(
                "Unknown {0} '{1}'. Known values: {2}.", kind, id, String.Join(", ", items.Keys)));
        }

        return item;
    }
}
