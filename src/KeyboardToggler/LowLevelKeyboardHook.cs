using System.ComponentModel;
using System.Runtime.InteropServices;

namespace KeyboardToggler;

internal sealed class KeyboardHookEventArgs : EventArgs
{
    internal required uint VirtualKey { get; init; }
    internal required uint ScanCode { get; init; }
    internal required bool Extended { get; init; }
    internal required bool Injected { get; init; }
    internal required bool IsKeyDown { get; init; }
    internal required bool IsKeyUp { get; init; }
    internal bool Suppress { get; set; }
}

internal sealed class LowLevelKeyboardHook : IDisposable
{
    private readonly NativeMethods.LowLevelKeyboardProc _callback;
    private readonly Action<KeyboardHookEventArgs> _handler;
    private IntPtr _hookHandle;
    private bool _disposed;

    internal LowLevelKeyboardHook(Action<KeyboardHookEventArgs> handler)
    {
        _handler = handler;
        _callback = HookCallback;

        _hookHandle = NativeMethods.SetWindowsHookEx(
            NativeMethods.WhKeyboardLl,
            _callback,
            NativeMethods.GetModuleHandle(null),
            0);

        if (_hookHandle == IntPtr.Zero)
        {
            throw new Win32Exception(
                Marshal.GetLastWin32Error(),
                "Unable to install the global keyboard hook.");
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var message = unchecked((int)wParam.ToInt64());
            var isKeyDown = message is NativeMethods.WmKeyDown or NativeMethods.WmSysKeyDown;
            var isKeyUp = message is NativeMethods.WmKeyUp or NativeMethods.WmSysKeyUp;

            if (isKeyDown || isKeyUp)
            {
                var data = Marshal.PtrToStructure<NativeMethods.KbdLlHookStruct>(lParam);
                var args = new KeyboardHookEventArgs
                {
                    VirtualKey = data.VkCode,
                    ScanCode = data.ScanCode,
                    Extended = (data.Flags & NativeMethods.LlkhfExtended) != 0,
                    Injected = (data.Flags &
                        (NativeMethods.LlkhfInjected | NativeMethods.LlkhfLowerIlInjected)) != 0,
                    IsKeyDown = isKeyDown,
                    IsKeyUp = isKeyUp
                };

                _handler(args);

                if (args.Suppress)
                {
                    return new IntPtr(1);
                }
            }
        }

        return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_hookHandle != IntPtr.Zero)
        {
            NativeMethods.UnhookWindowsHookEx(_hookHandle);
            _hookHandle = IntPtr.Zero;
        }
    }
}
