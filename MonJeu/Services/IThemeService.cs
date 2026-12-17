namespace MonJeu.Services;

/// <summary>
/// Changes the colors of the application. The settings screen depends on
/// this interface only, so it never touches Avalonia directly.
/// </summary>
public interface IThemeService
{
    bool IsDarkMode { get; set; }
}
