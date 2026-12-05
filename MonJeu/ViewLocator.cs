// ViewLocator.cs
using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using MonJeu.ViewModels;

namespace MonJeu;

/// <summary>
/// Finds the view of a view model by its name: GameViewModel is shown by GameView.
/// </summary>
public class ViewLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        if (data == null)
        {
            return new TextBlock { Text = "data was null" };
        }

        string name = data.GetType().FullName!.Replace("ViewModel", "View");
        Type? type = Type.GetType(name);
        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }

        return new TextBlock { Text = "Not Found: " + name };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
