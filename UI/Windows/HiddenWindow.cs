using System;
using System.Windows;
using System.Windows.Interop;

namespace Capsoul.UI.Windows;

public class HiddenWindow
{
    public IntPtr Hwnd { get; }

    private HwndSource _source;

    public HiddenWindow()
    {
        var parameters = new HwndSourceParameters("TrayWindow")
        {
            Width = 0,
            Height = 0,
            PositionX = 0,
            PositionY = 0,
            WindowStyle = 0x800000, // WS_POPUP
            ParentWindow = IntPtr.Zero
        };

        _source = new HwndSource(parameters);
        Hwnd = _source.Handle;

        // Підписуємося на hook повідомлень
        _source.AddHook(WndProc);
    }

    public event Action<int, IntPtr, IntPtr>? TrayMessage;

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        TrayMessage?.Invoke(msg, wParam, lParam);
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        _source.RemoveHook(WndProc);
        _source.Dispose();
    }
}
