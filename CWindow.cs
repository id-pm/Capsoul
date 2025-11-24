using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using static Lingy.Win32;

namespace Lingy
{
    public abstract class CWindow : Window
    {
        private readonly DispatcherTimer _followTimer;

        public WindowPositionMode PositionMode { get; set; } = WindowPositionMode.NearCursor;

        protected CWindow()
        {
            ShowInTaskbar = false;
            Background = Brushes.Transparent;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Topmost = true;
            SizeToContent = SizeToContent.WidthAndHeight;

            _followTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16) // 60 FPS
            };
            _followTimer.Tick += (s, e) => UpdateWindowPosition();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;

            int exStyle = (int)GetWindowLong(hwnd, GWL_EXSTYLE);
            exStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
            SetWindowLong(hwnd, GWL_EXSTYLE, (IntPtr)exStyle);
        }

        // -----------------------------
        // Основний метод викликається
        // -----------------------------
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
                    break;
            }
        }

        // -----------------------------
        // API: показати вікно
        // -----------------------------
        public new void Show()
        {
            base.Show();
            if (PositionMode == WindowPositionMode.FollowCursor)
                _followTimer.Start();

            UpdateWindowPosition();
        }

        public new void Hide()
        {
            _followTimer.Stop();
            base.Hide();
        }

        // =======================================================
        // МЕТОД 1: позиція біля курсора
        // =======================================================
        protected virtual void SetPositionNearCursor()
        {
            GetCursorPos(out POINT p);
            IntPtr hMonitor = MonitorFromPoint(p, MONITOR_DEFAULTTONEAREST);
            GetMonitorInfoScaled(hMonitor, out double workLeft, out double workTop, out double workRight, out double workBottom, out double dipX, out double dipY);

            double x = dipX + 8;
            double y = dipY + 8;

            if (x + ActualWidth > workRight) x = workRight - ActualWidth;
            if (y + ActualHeight > workBottom) y = workBottom - ActualHeight;
            if (x < workLeft) x = workLeft;
            if (y < workTop) y = workTop;

            Left = x;
            Top = y;
        }

        // =======================================================
        // МЕТОД 2: центр екрану
        // =======================================================
        protected virtual void SetPositionCenterScreen()
        {
            GetCursorPos(out POINT p);
            IntPtr hMonitor = MonitorFromPoint(p, MONITOR_DEFAULTTONEAREST);
            GetMonitorInfoScaled(hMonitor, out double workLeft, out double workTop, out double workRight, out double workBottom, out _, out _);

            double w = ActualWidth;
            double h = ActualHeight;

            Left = workLeft + (workRight - workLeft - w) / 2;
            Top = workTop + (workBottom - workTop - h) / 2;
        }

        // =======================================================
        // допоміжний DPI aware метод
        // =======================================================
        private void GetMonitorInfoScaled(
            IntPtr hMonitor,
            out double workLeft,
            out double workTop,
            out double workRight,
            out double workBottom,
            out double dipX,
            out double dipY)
        {
            GetCursorPos(out POINT p);
            _ = GetDpiForMonitor(hMonitor, MDT_EFFECTIVE_DPI, out uint dpiX, out uint dpiY);

            double scaleX = dpiX / 96.0;
            double scaleY = dpiY / 96.0;

            MONITORINFO mi = new MONITORINFO();
            mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            GetMonitorInfo(hMonitor, ref mi);

            workLeft = mi.rcWork.Left / scaleX;
            workTop = mi.rcWork.Top / scaleY;
            workRight = mi.rcWork.Right / scaleX;
            workBottom = mi.rcWork.Bottom / scaleY;

            dipX = p.X / scaleX;
            dipY = p.Y / scaleY;
        }
    }
}
