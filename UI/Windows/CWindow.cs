using Capsoul.Models;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using static Capsoul.Win32;
using static Capsoul.Win32.Monitor;
using static Capsoul.Win32.WindowApi;

namespace Capsoul
{
    public abstract class CWindow : Window
    {
        public WindowPositionMode PositionMode { get; set; } = WindowPositionMode.NearCursor;

        protected CWindow()
        {
            ShowInTaskbar = false;
            Background = Brushes.Transparent;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Topmost = true;
            SizeToContent = SizeToContent.WidthAndHeight;
        }
        public new virtual void Show()
        {
            base.Show();
            UpdateWindowPosition();
        }

        public new virtual void Hide()
        {
            base.Hide();
            CompositionTarget.Rendering -= OnRendering;
        }

        // -----------------------------
        //  MODE HANDLERS
        // -----------------------------
        private void OnRendering(object sender, EventArgs e)
        {
            SetPositionNearCursor();
        }
        protected void UpdateWindowPosition()
        {
            switch (PositionMode)
            {
                case WindowPositionMode.NearCursor:
                    SetPositionNearCursor();
                    break;

                case WindowPositionMode.CenterScreen:
                    SetPositionCenterScreen();
                    break;

                case WindowPositionMode.FollowCursor:
                    SetPositionNearCursor();
                    CompositionTarget.Rendering -= OnRendering;
                    CompositionTarget.Rendering += OnRendering;
                    break;
            }
        }

        // -----------------------------
        //  POSITIONING METHODS
        // -----------------------------

        protected virtual void SetPositionNearCursor()
        {
            Mouse.GetCursorPos(out POINT p);

            IntPtr hMonitor = MonitorFromPoint(p, MONITOR_DEFAULTTONEAREST);
            _ = GetDpiForMonitor(hMonitor, MDT_EFFECTIVE_DPI, out uint dpiX, out uint dpiY);

            double scaleX = dpiX / 96.0;
            double scaleY = dpiY / 96.0;

            MONITORINFO mi = new()
            {
                cbSize = Marshal.SizeOf<MONITORINFO>()
            };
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

        protected virtual void SetPositionCenterScreen()
        {
            Mouse.GetCursorPos(out POINT p);

            IntPtr hMonitor = MonitorFromPoint(p, MONITOR_DEFAULTTONEAREST);
            _ = GetDpiForMonitor(hMonitor, MDT_EFFECTIVE_DPI, out uint dpiX, out uint dpiY);

            double scaleX = dpiX / 96.0;
            double scaleY = dpiY / 96.0;

            MONITORINFO mi = new()
            {
                cbSize = Marshal.SizeOf<MONITORINFO>()
            };
            GetMonitorInfo(hMonitor, ref mi);

            double workLeft = mi.rcWork.Left / scaleX;
            double workTop = mi.rcWork.Top / scaleY;
            double workRight = mi.rcWork.Right / scaleX;
            double workBottom = mi.rcWork.Bottom / scaleY;

            double cw = ActualWidth;
            double ch = ActualHeight;

            double x = workLeft + (workRight - workLeft - cw) / 2;
            double y = workTop + (workBottom - workTop - ch) / 2;

            Left = x;
            Top = y;
        }

        // -----------------------------
        //  WINDOWS STYLES
        // -----------------------------

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            int exStyle = (int)GetWindowLongPtr(hwnd, GWL_EXSTYLE);
            exStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
            SetWindowLong(hwnd, GWL_EXSTYLE, (IntPtr)exStyle);
        }
    }
}
