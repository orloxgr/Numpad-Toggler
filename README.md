# Keyboard Toggler

A lightweight Windows tray utility that turns numpad keys into
press-once-to-repeat, press-again-to-stop toggles.

## How to use it

- Press **Numpad 0 + Numpad .** together to enable or disable toggle mode.
- While toggle mode is enabled, tap a supported numpad key once to start
  repeating it.
- Tap the same key again to stop it.
- You can toggle multiple numpad keys at the same time.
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

## Download the EXE

1. Open the repository's **Actions** tab.
2. Open the latest successful **Build Windows EXE** run.
3. Download the `KeyboardToggler-win-x64` artifact.
4. Extract and run `KeyboardToggler.exe`.

The executable is self-contained and does not require .NET or Python to be
installed. Because it is not code-signed, Windows SmartScreen may show an
unknown-publisher warning.

## Build locally

Install the .NET 8 SDK and run:

```bat
build.bat
```

The executable is created at:

```text
dist\KeyboardToggler.exe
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

Made by [Byron Iniotakis](https://iniotakis.com).

## License

[MIT License](LICENSE)
