# Keyboard Toggler

A lightweight Windows tray utility that turns numpad keys into
press-once-to-repeat, press-again-to-stop toggles.

## How to use it

- Press **Numpad 0 + Numpad .** together to enable or disable toggle mode.
- While toggle mode is enabled, tap a supported numpad key once to start
  repeating it.
- Tap the same key again to stop it.
- You can toggle multiple numpad keys at the same time.
- In **Settings**, you can switch from continuous repeating to periodic taps.
  Choose a base interval and random factor for more natural timing. For example,
  10 seconds with a 10% random factor produces a fresh delay between 9 and 11
  seconds after every tap.
- Press **Ctrl + Alt + F12** for an emergency reset. This disables toggle mode
  and releases every active key.
- Double-click the tray icon to enable or disable toggle mode. Right-click it
  for all available actions.

The activation keys must overlap within 300 milliseconds. Numpad 0 and Numpad .
can still be toggled individually by pressing either key on its own.

Supported keys:

`0`-`9`, `.`, `/`, `*`, `-`, `+`, and Numpad Enter.

Num Lock itself is deliberately not toggleable.

## How it works

Keyboard Toggler starts disabled and runs in the Windows notification area.
When enabled, it intercepts supported physical numpad presses and sends matching
Windows scan-code input. An active key repeats using your Windows keyboard delay
and repeat-speed settings until you press that key again.

Disabling toggle mode, using the emergency reset, or exiting the application
always releases every key held by Keyboard Toggler.

## Download

Open the [latest GitHub release](https://github.com/orloxgr/Numpad-Toggler/releases/latest)
and choose one of:

- `KeyboardToggler-Setup.exe` for the recommended installer.
- `KeyboardToggler.exe` for the portable version.

The installer offers an optional **Run Keyboard Toggler when Windows starts**
setting. The same setting is available in the welcome window shown on the
application's first launch.

Both downloads are self-contained and do not require .NET or Python to be
installed. Because they are not code-signed, Windows SmartScreen may show an
unknown-publisher warning.

Development builds are also available from successful **Build Windows
downloads** runs in the repository's **Actions** tab.

## First launch

On its first run, Keyboard Toggler shows a welcome window containing the usage
instructions, supported keys, safety shortcut, author information, and a
**Run Keyboard Toggler when Windows starts** checkbox. It also includes the
toggle behavior settings:

- Continuous Windows-style repeating.
- Randomized periodic key taps with a configurable interval and percentage.

Select your preference and click **Minimize to tray**. The application then
continues running in the Windows notification area. These options remain
available from **Settings...** in the tray menu.

## Build locally

Install the .NET 8 SDK and Inno Setup 6, then run:

```bat
build.bat
```

Inno Setup can be installed with:

```powershell
winget install --id JRSoftware.InnoSetup -e
```

The executable is created at:

```text
dist\KeyboardToggler.exe
dist\KeyboardToggler-Setup.exe
```

## Compatibility

Keyboard Toggler uses the Windows low-level keyboard hook and `SendInput` APIs.
Some games and applications use input systems that ignore injected events, so
compatibility cannot be guaranteed. Automated or repeating input may also be
restricted by a game's terms or anti-cheat rules.

## Platform

- Windows 10 or Windows 11
- 64-bit x86 processor

## Author

Made by Byron Iniotakis — [Buy me a Beer](https://iniotakis.com).

## License

[MIT License](LICENSE)
