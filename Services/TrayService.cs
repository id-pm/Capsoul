using Capsoul.UI.Windows;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static Capsoul.Win32;
using static Capsoul.Win32.Tray;

namespace Capsoul.Services;

public sealed class TrayService : IAppService
{
    private IntPtr _menuHandle;
    private NOTIFYICONDATA _iconData;

    #region IAppService

    private bool _isRunning;
    public bool IsRunning => _isRunning;
    public async Task StartAsync(CancellationToken token = default)
    {
        if (_isRunning) return;
        _hiddenWindow.TrayMessage += OnTrayMessage;

        _menuHandle = CreatePopupMenu();
        AppendMenu(_menuHandle, MF_STRING, (UIntPtr)1, "Open");
        AppendMenu(_menuHandle, MF_SEPARATOR, UIntPtr.Zero, null);
        AppendMenu(_menuHandle, MF_STRING, (UIntPtr)2, "Exit");

        CreateTrayIcon();
        
        _isRunning = true;
    }
    public async Task StopAsync(CancellationToken token = default)
    {
        if (!_isRunning) return;

        Shell_NotifyIcon(NIM_DELETE, ref _iconData);

        if (_menuHandle != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(_menuHandle);
            _menuHandle = IntPtr.Zero;
        }
        _hiddenWindow.TrayMessage -= OnTrayMessage;

        _isRunning = false;
    }


    #endregion

    private readonly HiddenWindow _hiddenWindow;
    public TrayService()
    {
        _hiddenWindow = new HiddenWindow();
        
    }
    private void OnTrayMessage(int msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == WM_TRAY)
        {
            switch (lParam)
            {
                case WM_LBUTTONDBLCLK:
                    ShowMainWindow();
                    break;
                case WM_RBUTTONUP:
                    POINT pt;
                    Mouse.GetCursorPos(out pt);
                    ShowContextMenu(pt.X, pt.Y);
                    break;
            }
        }
    }
    private void ChangeTrayIcon()
    {
        var iconPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "tray2.ico");

        IntPtr newIcon = LoadImage(
                    IntPtr.Zero,
                    iconPath,
                    IMAGE_ICON,
                    16,
                    16,
                    LR_LOADFROMFILE);
        _iconData.hIcon = newIcon;
        Shell_NotifyIcon(NIM_MODIFY, ref _iconData);
    }
    private void CreateTrayIcon()
    {
        var iconPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "tray.ico");
        IntPtr hIcon = LoadImage(
            IntPtr.Zero,
            iconPath,
            IMAGE_ICON,
            16,
            16,
            LR_LOADFROMFILE);

        _iconData = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = _hiddenWindow.Hwnd,
            uID = 1,
            uFlags = NIF_ICON | NIF_MESSAGE | NIF_TIP,
            uCallbackMessage = WM_TRAY,
            hIcon = hIcon,
            szTip = "Capsoul"
        };

        Shell_NotifyIcon(NIM_ADD, ref _iconData);

    }
    private void ShowContextMenu(int x=0, int y=0)
    {
        var _hwnd = _hiddenWindow.Hwnd;
        SetForegroundWindow(_hwnd);
        int cmd = TrackPopupMenu(
            _menuHandle,
            TPM_LEFTALIGN | TPM_BOTTOMALIGN | TPM_RIGHTBUTTON,
            x,
            y,
            0,
            _hwnd,
            IntPtr.Zero);

        switch (cmd)
        {
            case 1:
                ShowMainWindow();
                break;
            case 2:
                Application.Current.Shutdown();
                break;
        }
    }

    private static void ShowMainWindow()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var win = Application.Current.MainWindow;
            win.Show();
            win.WindowState = WindowState.Maximized;
            win.Activate();
        });
    }
}
