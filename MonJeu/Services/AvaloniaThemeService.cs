using Avalonia;
using Avalonia.Styling;

namespace MonJeu.Services;

/// <summary>
/// Switches the Avalonia theme between light and dark.
/// </summary>
public class AvaloniaThemeService : IThemeService
{
    public bool IsDarkMode
    {
        get
        {
            Application? application = Application.Current;
            return application != null && application.ActualThemeVariant == ThemeVariant.Dark;
        }
        set
        {
            Application? application = Application.Current;
            if (application != null)
            {
                application.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light;
            }
        }
    }
}
