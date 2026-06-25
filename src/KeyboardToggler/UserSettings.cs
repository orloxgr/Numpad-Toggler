using Microsoft.Win32;

namespace KeyboardToggler;

internal static class UserSettings
{
    private const string SettingsKeyPath =
        @"Software\Byron Iniotakis\Keyboard Toggler";
    private const string WelcomeShownValueName = "WelcomeShown";
    private const string PeriodicPressValueName = "PeriodicPressEnabled";
    private const string IntervalSecondsValueName = "IntervalSeconds";
    private const string RandomFactorValueName = "RandomFactorPercent";
    private const string StartupKeyPath =
        @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "KeyboardToggler";

    internal static bool WelcomeHasBeenShown()
    {
        using var key = Registry.CurrentUser.OpenSubKey(SettingsKeyPath);
        return key?.GetValue(WelcomeShownValueName) is int value && value == 1;
    }

    internal static void MarkWelcomeAsShown()
    {
        using var key = Registry.CurrentUser.CreateSubKey(SettingsKeyPath);
        key.SetValue(WelcomeShownValueName, 1, RegistryValueKind.DWord);
    }

    internal static BehaviorOptions LoadBehaviorOptions()
    {
        var defaults = BehaviorOptions.Default;
        using var key = Registry.CurrentUser.OpenSubKey(SettingsKeyPath);

        if (key is null)
        {
            return defaults;
        }

        return new BehaviorOptions(
            PeriodicPressEnabled:
                ReadDword(key, PeriodicPressValueName, 0) == 1,
            IntervalSeconds: Math.Clamp(
                ReadDword(
                    key,
                    IntervalSecondsValueName,
                    defaults.IntervalSeconds),
                1,
                3600),
            RandomFactorPercent: Math.Clamp(
                ReadDword(
                    key,
                    RandomFactorValueName,
                    defaults.RandomFactorPercent),
                0,
                100));
    }

    internal static void SaveBehaviorOptions(BehaviorOptions options)
    {
        using var key = Registry.CurrentUser.CreateSubKey(SettingsKeyPath);
        key.SetValue(
            PeriodicPressValueName,
            options.PeriodicPressEnabled ? 1 : 0,
            RegistryValueKind.DWord);
        key.SetValue(
            IntervalSecondsValueName,
            Math.Clamp(options.IntervalSeconds, 1, 3600),
            RegistryValueKind.DWord);
        key.SetValue(
            RandomFactorValueName,
            Math.Clamp(options.RandomFactorPercent, 0, 100),
            RegistryValueKind.DWord);
    }

    internal static bool RunWithWindowsIsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(StartupKeyPath);
        return key?.GetValue(StartupValueName) is string value &&
               !string.IsNullOrWhiteSpace(value);
    }

    internal static void SetRunWithWindows(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(StartupKeyPath);

        if (enabled)
        {
            var command = $"\"{Application.ExecutablePath}\"";
            key.SetValue(StartupValueName, command, RegistryValueKind.String);
            return;
        }

        key.DeleteValue(StartupValueName, throwOnMissingValue: false);
    }

    private static int ReadDword(
        RegistryKey key,
        string valueName,
        int defaultValue) =>
        key.GetValue(valueName) is int value ? value : defaultValue;
}
