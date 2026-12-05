using CommunityToolkit.Mvvm.ComponentModel;

namespace MonJeu.ViewModels;

/// <summary>
/// Abstract base class of the view models: every screen is observable
/// (INotifyPropertyChanged comes from ObservableObject).
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
}
