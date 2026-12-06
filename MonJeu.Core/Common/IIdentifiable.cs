namespace MonJeu.Core.Common;

/// <summary>
/// Something that can be found by a unique text identifier,
/// for example from a configuration file.
/// </summary>
public interface IIdentifiable
{
    string Id { get; }
}
