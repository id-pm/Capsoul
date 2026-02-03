using Capsoul.Models;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Capsoul
{
#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time
    internal static partial class Win32
    {
        #region Structs

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
        #endregion

        #region Keyboard

        internal static partial class Keyboard
        {
            [UnmanagedFunctionPointer(CallingConvention.Winapi)]
            public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

            public const int WH_KEYBOARD_LL = 13;
            public const int WM_KEYDOWN = 0x0100;
            public const int WM_SYSKEYDOWN = 0x0104;
            public const int WM_KEYUP = 0x0101;
            public const int WM_SETTINGCHANGE = 0x001A;
            public const int WM_INPUTLANGCHANGEREQUEST = 0x0050;
            public const int KEYEVENTF_KEYUP = 0x0002;
            public const int KEYEVENTF_EXTENDEDKEY = 0x1;

            public const byte VK_CONTROL = 0x11;
            public const byte VK_V = 0x56;
            public const byte VK_C = 0x43;

            public const int LLKHF_EXTENDED = 0x01;
            public const int LLKHF_INJECTED = 0x10;
            public const int LLKHF_ALTDOWN = 0x20;
            public const int LLKHF_UP = 0x80;

            public const uint SPI_SETDEFAULTINPUTLANG = 0x005A;
            public const uint SPIF_SENDWININICHANGE = 0x02;

            public const uint LOCALE_SISO639LANGNAME = 0x59;

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            internal static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

            [LibraryImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool UnloadKeyboardLayout(IntPtr hkl);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)]
            internal static partial nint GetKeyboardLayout(uint idThread);

            [DllImport("user32.dll")]
            public static extern bool GetKeyboardState(byte[] lpKeyState);

            [DllImport("user32.dll")]
            public static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState, [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);

            [DllImport("user32.dll")]
            public static extern int GetKeyboardLayoutList(int nBuff, [Out] IntPtr[] lpList);

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
            public static extern int GetLocaleInfo(uint Locale, uint LCType, StringBuilder lpLCData, int cchData);

            [DllImport("user32.dll", CharSet = CharSet.Unicode)]
            public static extern bool GetKeyboardLayoutName(StringBuilder pwszKLID);

            [LibraryImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

            [DllImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool UnhookWindowsHookEx(IntPtr hhk);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)]
            internal static partial nint ActivateKeyboardLayout(IntPtr hkl, uint Flags);

            [DllImport("user32.dll", SetLastError = true)]
            internal static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

            [LibraryImport("user32.dll")]
            public static partial short GetAsyncKeyState(int vKey);

            [LibraryImport("user32.dll")]
            public static partial short GetKeyState(int nVirtKey);

            [DllImport("user32.dll", SetLastError = true)]
            public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

            public static IntPtr SetHook(LowLevelKeyboardProc proc)
            {
                using (Process curProcess = Process.GetCurrentProcess())
                {
                    using (ProcessModule curModule = curProcess.MainModule!)
                    {
                        return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
                    }
                }
            }

            public static void ToggleCapsLock()
            {
                byte vk = (byte)System.Windows.Input.KeyInterop.VirtualKeyFromKey(System.Windows.Input.Key.CapsLock);
                keybd_event(vk, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
                keybd_event(vk, 0x45, KEYEVENTF_KEYUP, UIntPtr.Zero);
            }
        }
        #endregion

        #region Monitor
        public static partial class Monitor
        {
            [StructLayout(LayoutKind.Sequential)]
            public struct MONITORINFO
            {
                public int cbSize;
                public RECT rcMonitor;
                public RECT rcWork;
                public uint dwFlags;
            }
            public delegate void WinEventDelegate(IntPtr hWinEventHook, int eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

            public const int MONITOR_DEFAULTTONEAREST = 2;
            public const int MDT_EFFECTIVE_DPI = 0;
            public const int EVENT_SYSTEM_FOREGROUND = 0x0003;
            public const int WINEVENT_OUTOFCONTEXT = 0;

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool UnhookWinEvent(IntPtr hWinEventHook);

            [DllImport("user32.dll", SetLastError = true)]
            public static extern nint SetWinEventHook(int eventMin, int eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, int idProcess, int idThread, int dwFlags);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint MonitorFromWindow(IntPtr hwnd, int flags);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint MonitorFromPoint(POINT pt, uint dwFlags);

            [DllImport("user32.dll")]
            public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

            [LibraryImport("shcore.dll")]
            public static partial int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

        }
        #endregion

        #region Mouse
        public static partial class Mouse
        {
            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool GetCursorPos(out POINT lpPoint);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool SetCursorPos(int X, int Y);
        }
        #endregion

        #region Clipboard
        public static partial class Clipboard
        {
            public const uint CF_UNICODETEXT = 13;

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool OpenClipboard(IntPtr hWndNewOwner);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool CloseClipboard();

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool EmptyClipboard();

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint SetClipboardData(uint uFormat, IntPtr hMem);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint GetClipboardData(uint uFormat);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool IsClipboardFormatAvailable(uint format);

            [LibraryImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint GlobalAlloc(uint uFlags, UIntPtr dwBytes);

            [LibraryImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint GlobalLock(IntPtr hMem);

            [LibraryImport("kernel32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool GlobalUnlock(IntPtr hMem);

            [LibraryImport("kernel32.dll", SetLastError = true)]
            public static partial UIntPtr GlobalSize(IntPtr hMem);
        }
        #endregion

        #region Tray/Menu
        public static partial class Tray
        {
            [StructLayout(LayoutKind.Sequential)]
            public struct NOTIFYICONDATA
            {
                public int cbSize;
                public IntPtr hWnd;
                public int uID;
                public int uFlags;
                public int uCallbackMessage;
                public IntPtr hIcon;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
                public string szTip;
            }

            public const int WM_USER = 0x0400;
            public const int WM_TRAY = WM_USER + 1;

            public const int NIM_ADD = 0x00000000;
            public const int NIM_MODIFY = 0x00000001;
            public const int NIM_DELETE = 0x00000002;

            public const int NIF_MESSAGE = 0x00000001;
            public const int NIF_ICON = 0x00000002;
            public const int NIF_TIP = 0x00000004;

            public const int IMAGE_ICON = 1;
            public const int LR_LOADFROMFILE = 0x0010;

            public const uint MF_STRING = 0x0000;
            public const uint MF_SEPARATOR = 0x0800;

            public const uint TPM_LEFTALIGN = 0x0000;
            public const uint TPM_BOTTOMALIGN = 0x0020;
            public const uint TPM_RIGHTBUTTON = 0x0002;

            public const int WM_RBUTTONUP = 0x0205;
            public const int WM_LBUTTONDBLCLK = 0x0203;


            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint CreatePopupMenu();

            [DllImport("user32.dll", CharSet = CharSet.Unicode)]
            public static extern bool AppendMenu(IntPtr hMenu, uint uFlags, UIntPtr uIDNewItem, string lpNewItem);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool SetForegroundWindow(IntPtr hWnd);

            [LibraryImport("user32.dll")]
            public static partial int TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

            [DllImport("shell32.dll")]
            public static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA data);

            [DllImport("user32.dll", CharSet = CharSet.Unicode)]
            public static extern IntPtr LoadImage(
                IntPtr hInst,
                string lpszName,
                uint uType,
                int cxDesired,
                int cyDesired,
                uint fuLoad);
        }
        #endregion

        #region Window
        public static partial class WindowApi
        {
            public const int GWL_EXSTYLE = -20;
            public const int GWL_STYLE = -16;

            public const int WS_EX_NOACTIVATE = 0x08000000;
            public const int WS_EX_TOOLWINDOW = 0x00000080;
            public const int WS_CAPTION = 0x00C00000;
            public const int WS_THICKFRAME = 0x00040000;

            public const int HWND_BROADCAST = 0xffff;

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint GetForegroundWindow();

            [LibraryImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
            internal static partial nint GetWindowLongPtr(nint hWnd, int nIndex);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

            [LibraryImport("user32.dll")]
            [return: MarshalAs(UnmanagedType.SysInt)] internal static partial nint SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        }
        #endregion

        #region Helper
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);
        #endregion
    }
}
#pragma warning restore SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time
