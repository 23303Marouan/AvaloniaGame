// ViewModels/SettingsViewModel.cs
using System;
using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MonJeu.ViewModels;

/// <summary>
/// Settings screen.
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    private double soundVolume = 100;

    [ObservableProperty]
    private double musicVolume = 100;

    [ObservableProperty]
    private bool visualEffectsEnabled = true;

    [ObservableProperty]
    private bool fullscreenEnabled = false;

    [ObservableProperty]
    private bool darkModeEnabled = false;

    public string InfoText { get { return "Paramètres / Réglages"; } }

    partial void OnDarkModeEnabledChanged(bool value)
    {
        Application? application = Application.Current;
        if (application == null)
        {
            return;
        }

        if (value)
        {
            application.RequestedThemeVariant = ThemeVariant.Dark;
        }
        else
        {
            application.RequestedThemeVariant = ThemeVariant.Light;
        }
    }

    partial void OnSoundVolumeChanged(double value)
    {
        Console.WriteLine(String.Format("Volume du son : {0}%", value));
    }

    partial void OnMusicVolumeChanged(double value)
    {
        Console.WriteLine(String.Format("Volume de la musique : {0}%", value));
    }
}
