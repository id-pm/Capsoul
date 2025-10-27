using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace Lingy
{
    public abstract class CWindow : Window
    {
        protected CWindow() 
        {
            ShowInTaskbar = false;
            Background = Brushes.Transparent;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Topmost = true;
            SizeToContent = SizeToContent.WidthAndHeight;
#if DEBUG
            //Background = Brushes.RosyBrown;
            //Width = 200;
            //Height = 100;
            //AllowsTransparency = false;
            //WindowStyle = WindowStyle.ToolWindow;
#endif
        }
        protected virtual void SetPositionNearCursor()
        {
            GetCursorPos(out POINT p);
            IntPtr hMonitor = MonitorFromPoint(p, MONITOR_DEFAULTTONEAREST);
            _ = GetDpiForMonitor(hMonitor, MDT_EFFECTIVE_DPI, out uint dpiX, out uint dpiY);

            double scaleX = dpiX / 96.0;
            double scaleY = dpiY / 96.0;

            MONITORINFO mi = new MONITORINFO();
            mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            GetMonitorInfo(hMonitor, ref mi);

            double workLeft = mi.rcWork.Left / scaleX;
            double workTop = mi.rcWork.Top / scaleY;
            double workRight = mi.rcWork.Right / scaleX;
            double workBottom = mi.rcWork.Bottom / scaleY;

            double dipX = p.X / scaleX;
            double dipY = p.Y / scaleY;

            double x = dipX + 5;
            double y = dipY + 5;

            if (x + ActualWidth > workRight) x = workRight - ActualWidth;
            if (y + ActualHeight > workBottom) y = workBottom - ActualHeight;
            if (x < workLeft) x = workLeft;
            if (y < workTop) y = workTop;

            Left = x;
            Top = y;
        }
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            int exStyle = (int)GetWindowLong(hwnd, GWL_EXSTYLE);
            exStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
            SetWindowLong(hwnd, GWL_EXSTYLE, (IntPtr)exStyle);
        }

        #region DllImports

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;

        private const uint MONITOR_DEFAULTTONEAREST = 2;
        private const int MDT_EFFECTIVE_DPI = 0;

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);
        #endregion
    }
}
