using System;
using MonJeu.Core.Game;

namespace MonJeu.ViewModels;

/// <summary>A level in the level list.</summary>
public class LevelItemViewModel : ViewModelBase
{
    private readonly LevelDefinition definition;

    public LevelItemViewModel(LevelDefinition definition)
    {
        this.definition = definition;
    }

    public LevelDefinition Definition { get { return definition; } }

    public string Name { get { return definition.Name; } }

    public string Description { get { return definition.Description; } }

    public string Details
    {
        get
        {
            return String.Format(
                "{0} vagues · {1} or au départ · {2} PV",
                definition.Waves.Count, definition.StartingGold, definition.BaseHealth);
        }
    }
}
