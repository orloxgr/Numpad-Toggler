using System.Reflection;

namespace KeyboardToggler;

internal static class AppInfo
{
    internal const string WebsiteUrl = "https://iniotakis.com";
    internal const string RepositoryUrl =
        "https://github.com/orloxgr/Numpad-Toggler";

    private static string Version
    {
        get
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            return version is null
                ? "1.1.0"
                : $"{version.Major}.{version.Minor}.{version.Build}";
        }
    }

    internal static string AboutText => string.Join(
        Environment.NewLine,
        new[]
        {
            $"Keyboard Toggler {Version}",
            "",
            "A lightweight Windows tray utility that turns numpad keys into " +
            "press-once-to-repeat, press-again-to-stop toggles.",
            "",
            "HOW TO USE",
            "• Press Numpad 0 + Numpad . together to enable or disable toggle mode.",
            "• While enabled, tap a numpad key once to start repeating it.",
            "• Tap the same key again to stop it.",
            "• Multiple numpad keys can repeat at the same time.",
            "• Repetition follows your Windows keyboard delay and speed settings.",
            "• Settings can switch active keys to randomized periodic taps.",
            "",
            "SUPPORTED KEYS",
            "Numpad 0–9, ., /, *, -, +, and Enter.",
            "",
            "SAFETY",
            "Press Ctrl + Alt + F12 at any time to disable toggle mode and " +
            "release every active key.",
            "",
            "Made by Byron Iniotakis"
        });
}
