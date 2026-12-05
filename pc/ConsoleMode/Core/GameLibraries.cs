namespace ConsoleMode.Core;

/// <summary>
/// Folders where game stores install their games. A program that runs from one of them is a game even when the process
/// that launched it can no longer be traced (a launcher stub that starts the real game and exits right away).
/// </summary>
public static class GameLibraries
{
    /// <summary>
    /// Path fragments of the store libraries. Every Steam library has a <c>steamapps\common</c> folder, wherever it is.
    /// <c>WindowsApps</c> is left out on purpose: many non-game Store apps (Spotify, WhatsApp...) live there.
    /// </summary>
    public static readonly string[] Folders =
    {
        @"\steamapps\common\",
        @"\Epic Games\",
        @"\GOG Games\",
        @"\GOG Galaxy\Games\",
        @"\XboxGames\",
        @"\EA Games\",
        @"\Ubisoft Game Launcher\games\",
    };

    /// <summary>The executable lives inside a game store library.</summary>
    public static bool Contains(string? executablePath)
    {
        if (string.IsNullOrEmpty(executablePath))
        {
            return false;
        }
        var path = executablePath.Replace('/', '\\');
        return Folders.Any(folder => path.Contains(folder, StringComparison.OrdinalIgnoreCase));
    }
}
