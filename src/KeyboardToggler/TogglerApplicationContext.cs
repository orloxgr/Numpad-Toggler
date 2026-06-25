using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KeyboardToggler;

internal sealed class TogglerApplicationContext : ApplicationContext
{
    private const int ActivationWindowMilliseconds = 300;

    private readonly HashSet<NumpadKey> _activeKeys = [];
    private readonly Dictionary<NumpadKey, long> _nextActionAt = [];
    private readonly HashSet<NumpadKey> _suppressedPhysicalKeys = [];
    private readonly System.Windows.Forms.Timer _activationTimer;
    private readonly System.Windows.Forms.Timer _repeatTimer;
    private readonly int _initialRepeatDelayMilliseconds;
    private readonly int _repeatIntervalMilliseconds;
    private readonly Icon _disabledIcon;
    private readonly Icon _enabledIcon;
    private readonly NotifyIcon _trayIcon;
    private readonly ToolStripMenuItem _modeMenuItem;
    private readonly LowLevelKeyboardHook _keyboardHook;

    private NumpadKey? _pendingActivationKey;
    private BehaviorOptions _behaviorOptions;
    private bool _activationChordActive;
    private bool _modeEnabled;
    private bool _emergencyF12Down;
    private bool _disposed;

    internal TogglerApplicationContext()
    {
        _behaviorOptions = UserSettings.LoadBehaviorOptions();
        _disabledIcon = TrayIconFactory.Create(enabled: false);
        _enabledIcon = TrayIconFactory.Create(enabled: true);

        _modeMenuItem = new ToolStripMenuItem(
            "Enable toggle mode",
            image: null,
            onClick: (_, _) => ToggleMode());

        var releaseMenuItem = new ToolStripMenuItem(
            "Stop all active keys",
            image: null,
            onClick: (_, _) =>
            {
                StopAllActiveKeys();
                ShowStatus("All active numpad keys were stopped.");
            });

        var settingsMenuItem = new ToolStripMenuItem(
            "Settings...",
            image: null,
            onClick: (_, _) => ShowSettings());

        var aboutMenuItem = new ToolStripMenuItem(
            "About",
            image: null,
            onClick: (_, _) => ShowAbout());

        var exitMenuItem = new ToolStripMenuItem(
            "Exit",
            image: null,
            onClick: (_, _) => ExitThread());

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.AddRange(
        [
            _modeMenuItem,
            releaseMenuItem,
            new ToolStripSeparator(),
            settingsMenuItem,
            aboutMenuItem,
            exitMenuItem
        ]);

        _trayIcon = new NotifyIcon
        {
            ContextMenuStrip = contextMenu,
            Icon = _disabledIcon,
            Text = "Keyboard Toggler: disabled",
            Visible = true
        };
        _trayIcon.DoubleClick += (_, _) => ToggleMode();

        _activationTimer = new System.Windows.Forms.Timer
        {
            Interval = ActivationWindowMilliseconds
        };
        _activationTimer.Tick += (_, _) => CommitPendingActivationKey();

        _initialRepeatDelayMilliseconds =
            (Math.Clamp(SystemInformation.KeyboardDelay, 0, 3) + 1) * 250;

        var keyboardSpeed = Math.Clamp(SystemInformation.KeyboardSpeed, 0, 31);
        var repeatsPerSecond = 2.5 + keyboardSpeed * (27.5 / 31.0);
        _repeatIntervalMilliseconds = Math.Max(
            1,
            (int)Math.Round(1000.0 / repeatsPerSecond));

        _repeatTimer = new System.Windows.Forms.Timer
        {
            Interval = 10
        };
        _repeatTimer.Tick += (_, _) => ProcessActiveKeys();

        try
        {
            _keyboardHook = new LowLevelKeyboardHook(HandleKeyboardEvent);
        }
        catch
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _activationTimer.Dispose();
            _repeatTimer.Dispose();
            _disabledIcon.Dispose();
            _enabledIcon.Dispose();
            throw;
        }

        UpdateTrayState();
        ShowStatus(
            "Running. Press Numpad 0 + Numpad . together to enable toggle mode.");

        if (!UserSettings.WelcomeHasBeenShown())
        {
            Application.Idle += ShowWelcomeOnIdle;
        }
    }

    private void ShowWelcomeOnIdle(object? sender, EventArgs args)
    {
        Application.Idle -= ShowWelcomeOnIdle;

        using var welcomeForm = new WelcomeForm();
        welcomeForm.ShowDialog();
        ApplySavedBehaviorOptions();
    }

    private void HandleKeyboardEvent(KeyboardHookEventArgs args)
    {
        if (args.Injected)
        {
            return;
        }

        if (HandleEmergencyHotkey(args))
        {
            return;
        }

        if (!NumpadKeys.TryFind(args.ScanCode, args.Extended, out var key))
        {
            return;
        }

        if (args.IsKeyDown)
        {
            HandleNumpadKeyDown(args, key);
            return;
        }

        if (args.IsKeyUp)
        {
            HandleNumpadKeyUp(args, key);
        }
    }

    private bool HandleEmergencyHotkey(KeyboardHookEventArgs args)
    {
        if (args.VirtualKey != NativeMethods.VkF12)
        {
            return false;
        }

        if (args.IsKeyDown &&
            IsKeyPhysicallyDown(NativeMethods.VkControl) &&
            IsKeyPhysicallyDown(NativeMethods.VkMenu))
        {
            args.Suppress = true;

            if (!_emergencyF12Down)
            {
                _emergencyF12Down = true;
                DisableModeAndReleaseAll();
                ShowStatus("Emergency reset: toggle mode disabled and all keys released.");
            }

            return true;
        }

        if (args.IsKeyUp && _emergencyF12Down)
        {
            _emergencyF12Down = false;
            args.Suppress = true;
            return true;
        }

        return false;
    }

    private static bool IsKeyPhysicallyDown(int virtualKey) =>
        (NativeMethods.GetAsyncKeyState(virtualKey) & 0x8000) != 0;

    private void HandleNumpadKeyDown(
        KeyboardHookEventArgs args,
        NumpadKey key)
    {
        if (key.IsActivationKey)
        {
            args.Suppress = true;

            if (!_suppressedPhysicalKeys.Add(key))
            {
                return;
            }

            HandleActivationKeyDown(key);
            return;
        }

        if (!_modeEnabled)
        {
            return;
        }

        args.Suppress = true;

        // Ignore typematic repeat from a physically held key. A toggle happens
        // only once per physical press.
        if (!_suppressedPhysicalKeys.Add(key))
        {
            return;
        }

        ToggleActiveKey(key);
    }

    private void HandleNumpadKeyUp(
        KeyboardHookEventArgs args,
        NumpadKey key)
    {
        if (key.IsActivationKey)
        {
            args.Suppress = true;
            _suppressedPhysicalKeys.Remove(key);
            HandleActivationKeyUp(key);
            return;
        }

        // Suppress the matching release even if toggle mode was disabled while
        // the physical key was still down.
        if (_suppressedPhysicalKeys.Remove(key))
        {
            args.Suppress = true;
        }
    }

    private void HandleActivationKeyDown(NumpadKey key)
    {
        if (_activationChordActive)
        {
            return;
        }

        if (_pendingActivationKey is null)
        {
            _pendingActivationKey = key;
            _activationTimer.Start();
            return;
        }

        if (_pendingActivationKey.Value != key)
        {
            _activationTimer.Stop();
            _pendingActivationKey = null;
            _activationChordActive = true;
            ToggleMode();
        }
    }

    private void HandleActivationKeyUp(NumpadKey key)
    {
        if (_activationChordActive)
        {
            if (!_suppressedPhysicalKeys.Contains(NumpadKeys.Zero) &&
                !_suppressedPhysicalKeys.Contains(NumpadKeys.Decimal))
            {
                _activationChordActive = false;
            }

            return;
        }

        if (_pendingActivationKey == key)
        {
            // A quick solo tap is no longer eligible to become the activation
            // chord, so process it immediately rather than waiting 300 ms.
            CommitPendingActivationKey();
        }
    }

    private void CommitPendingActivationKey()
    {
        _activationTimer.Stop();

        if (_pendingActivationKey is not { } key)
        {
            return;
        }

        _pendingActivationKey = null;

        if (_modeEnabled)
        {
            ToggleActiveKey(key);
        }
        else
        {
            ReplayTap(key);
        }
    }

    private void ToggleMode()
    {
        if (_modeEnabled)
        {
            DisableModeAndReleaseAll();
            ShowStatus("Toggle mode disabled. All active keys were stopped.");
            return;
        }

        _modeEnabled = true;
        UpdateTrayState();
        ShowStatus(_behaviorOptions.PeriodicPressEnabled
            ? "Toggle mode enabled. Tap a numpad key to start or stop timed presses."
            : "Toggle mode enabled. Tap a numpad key to hold or release it.");
    }

    private void DisableModeAndReleaseAll()
    {
        _activationTimer.Stop();
        _pendingActivationKey = null;
        _modeEnabled = false;
        StopAllActiveKeys();
        UpdateTrayState();
    }

    private void ToggleActiveKey(NumpadKey key)
    {
        if (_activeKeys.Remove(key))
        {
            _nextActionAt.Remove(key);

            if (!_behaviorOptions.PeriodicPressEnabled)
            {
                SendKey(key, keyDown: false);
            }
        }
        else
        {
            _activeKeys.Add(key);

            if (_behaviorOptions.PeriodicPressEnabled)
            {
                _nextActionAt[key] =
                    Environment.TickCount64 + GetNextPeriodicDelayMilliseconds();
            }
            else
            {
                SendKey(key, keyDown: true);
                _nextActionAt[key] =
                    Environment.TickCount64 + _initialRepeatDelayMilliseconds;
            }
        }

        UpdateRepeatTimer();
        UpdateTrayState();
    }

    private void ProcessActiveKeys()
    {
        if (!_modeEnabled || _activeKeys.Count == 0)
        {
            _repeatTimer.Stop();
            return;
        }

        var now = Environment.TickCount64;

        foreach (var key in _activeKeys)
        {
            if (!_nextActionAt.TryGetValue(key, out var nextActionAt))
            {
                _nextActionAt[key] = now + (
                    _behaviorOptions.PeriodicPressEnabled
                        ? GetNextPeriodicDelayMilliseconds()
                        : _initialRepeatDelayMilliseconds);
                continue;
            }

            if (now < nextActionAt)
            {
                continue;
            }

            if (_behaviorOptions.PeriodicPressEnabled)
            {
                ReplayTap(key);
                _nextActionAt[key] =
                    now + GetNextPeriodicDelayMilliseconds();
            }
            else
            {
                // Windows only auto-repeats physical keyboard input. Re-send
                // key-down to reproduce typematic behavior for injected keys.
                SendKey(key, keyDown: true);
                _nextActionAt[key] = now + _repeatIntervalMilliseconds;
            }
        }
    }

    private int GetNextPeriodicDelayMilliseconds()
    {
        var baseMilliseconds = _behaviorOptions.IntervalSeconds * 1000.0;
        var randomFactor = _behaviorOptions.RandomFactorPercent / 100.0;
        var randomOffset = (Random.Shared.NextDouble() * 2.0 - 1.0) *
                           randomFactor;

        return Math.Max(
            100,
            (int)Math.Round(baseMilliseconds * (1.0 + randomOffset)));
    }

    private void UpdateRepeatTimer()
    {
        if (_modeEnabled && _activeKeys.Count > 0)
        {
            _repeatTimer.Start();
        }
        else
        {
            _repeatTimer.Stop();
        }
    }

    private void ReplayTap(NumpadKey key)
    {
        SendKey(key, keyDown: true);
        SendKey(key, keyDown: false);
    }

    private void StopAllActiveKeys()
    {
        _repeatTimer.Stop();
        _nextActionAt.Clear();

        if (!_behaviorOptions.PeriodicPressEnabled)
        {
            foreach (var key in _activeKeys.ToArray())
            {
                SendKey(key, keyDown: false);
            }
        }

        _activeKeys.Clear();
        UpdateTrayState();
    }

    private static void SendKey(NumpadKey key, bool keyDown)
    {
        var flags = NativeMethods.KeyeventfScanCode;

        if (key.Extended)
        {
            flags |= NativeMethods.KeyeventfExtendedKey;
        }

        if (!keyDown)
        {
            flags |= NativeMethods.KeyeventfKeyUp;
        }

        var input = new NativeMethods.Input
        {
            Type = NativeMethods.InputKeyboard,
            Union = new NativeMethods.InputUnion
            {
                Keyboard = new NativeMethods.KeybdInput
                {
                    VirtualKey = 0,
                    ScanCode = key.ScanCode,
                    Flags = flags,
                    Time = 0,
                    ExtraInfo = UIntPtr.Zero
                }
            }
        };

        var sent = NativeMethods.SendInput(
            1,
            [input],
            Marshal.SizeOf<NativeMethods.Input>());

        if (sent != 1)
        {
            throw new Win32Exception(
                Marshal.GetLastWin32Error(),
                $"Windows could not send Numpad {key.DisplayName}.");
        }
    }

    private void UpdateTrayState()
    {
        if (_trayIcon is null)
        {
            return;
        }

        _trayIcon.Icon = _modeEnabled ? _enabledIcon : _disabledIcon;
        _modeMenuItem.Text = _modeEnabled
            ? "Disable toggle mode"
            : "Enable toggle mode";

        var activeSummary = _activeKeys.Count == 0
            ? "none"
            : string.Join(", ", _activeKeys.Select(key => key.DisplayName));

        // NotifyIcon.Text is limited to 63 characters on supported Windows
        // versions, so show only the count when the full list is too long.
        var tooltip = _modeEnabled
            ? $"Keyboard Toggler: enabled; active: {activeSummary}"
            : "Keyboard Toggler: disabled";

        if (tooltip.Length > 63)
        {
            tooltip = $"Keyboard Toggler: enabled; active keys: {_activeKeys.Count}";
        }

        _trayIcon.Text = tooltip;
    }

    private void ShowStatus(string message)
    {
        _trayIcon.BalloonTipTitle = "Keyboard Toggler";
        _trayIcon.BalloonTipText = message;
        _trayIcon.BalloonTipIcon = ToolTipIcon.Info;
        _trayIcon.ShowBalloonTip(2500);
    }

    private static void ShowAbout()
    {
        using var aboutForm = new AboutForm();
        aboutForm.ShowDialog();
    }

    private void ShowSettings()
    {
        DisableModeAndReleaseAll();

        using var settingsForm = new SettingsForm();
        if (settingsForm.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        ApplySavedBehaviorOptions();
        ShowStatus("Settings saved. Toggle mode remains disabled.");
    }

    private void ApplySavedBehaviorOptions()
    {
        StopAllActiveKeys();
        _behaviorOptions = UserSettings.LoadBehaviorOptions();
        UpdateTrayState();
    }

    protected override void ExitThreadCore()
    {
        if (_disposed)
        {
            base.ExitThreadCore();
            return;
        }

        _disposed = true;
        Application.Idle -= ShowWelcomeOnIdle;
        _activationTimer.Stop();
        _repeatTimer.Stop();
        _pendingActivationKey = null;

        try
        {
            StopAllActiveKeys();
        }
        finally
        {
            _keyboardHook.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _activationTimer.Dispose();
            _repeatTimer.Dispose();
            _disabledIcon.Dispose();
            _enabledIcon.Dispose();
        }

        base.ExitThreadCore();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_disposed)
        {
            ExitThreadCore();
        }

        base.Dispose(disposing);
    }
}
