// Messages/NavigationMessage.cs
using CommunityToolkit.Mvvm.Messaging.Messages;
using MonJeu.ViewModels;

namespace MonJeu.Messages;

/// <summary>
/// Message sent to ask the main window to show another screen.
/// </summary>
public class NavigationMessage : ValueChangedMessage<ViewModelBase>
{
    public NavigationMessage(ViewModelBase viewModel) :
        base(viewModel)
    {
    }
}
