using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static Lingy.Win32;

namespace Lingy
{
    internal class FullscreenMonitorService : IAppService
    {
        public bool IsRunning { get; private set; }

        private IntPtr _hook = IntPtr.Zero;
        private WinEventDelegate? _callback;

        #region IAppService

        public Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning)
                return Task.CompletedTask;

            _callback = WinEventProc;

            _hook = SetWinEventHook(
                EVENT_SYSTEM_FOREGROUND,
                EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero,
                _callback,
                0,
                0,
                WINEVENT_OUTOFCONTEXT);

            IsRunning = _hook != IntPtr.Zero;
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken token = default)
        {
            if (!IsRunning)
                return Task.CompletedTask;

            if (_hook != IntPtr.Zero)
            {
                UnhookWinEvent(_hook);
                _hook = IntPtr.Zero;
            }

            _callback = null;
            IsRunning = false;

            return Task.CompletedTask;
        }

        #endregion

        private void WinEventProc(
            IntPtr hWinEventHook,
            int eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime)
        {
            bool isGame = IsFullscreen(hwnd);

            Application.Current?.Dispatcher.Invoke(() =>
            {
                AppState.Instance.IsGameMode = isGame;
            });
        }
        public static bool IsFullscreen(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
                return false;

            if (!GetWindowRect(hwnd, out RECT win))
                return false;

            IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
            if (monitor == IntPtr.Zero)
                return false;

            MONITORINFO mi = new() { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (!GetMonitorInfo(monitor, ref mi))
                return false;

            bool coversMonitor =
                win.Left <= mi.rcMonitor.Left &&
                win.Top <= mi.rcMonitor.Top &&
                win.Right >= mi.rcMonitor.Right &&
                win.Bottom >= mi.rcMonitor.Bottom;

            bool hasBorder = HasBorder(hwnd);

            return coversMonitor && !hasBorder;
        }
        private static bool HasBorder(IntPtr hwnd)
        {
            IntPtr style = GetWindowLong(hwnd, GWL_STYLE);
            return (style & WS_CAPTION) != 0 || (style & WS_THICKFRAME) != 0;
        }
    }
}
