using Lingy.UI.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Lingy
{
    public enum Key
    {
        // Букви
        A = 0x41,
        B = 0x42,
        C = 0x43,
        D = 0x44,
        E = 0x45,
        F = 0x46,
        G = 0x47,
        H = 0x48,
        I = 0x49,
        J = 0x4A,
        K = 0x4B,
        L = 0x4C,
        M = 0x4D,
        N = 0x4E,
        O = 0x4F,
        P = 0x50,
        Q = 0x51,
        R = 0x52,
        S = 0x53,
        T = 0x54,
        U = 0x55,
        V = 0x56,
        W = 0x57,
        X = 0x58,
        Y = 0x59,
        Z = 0x5A,

        // Цифри
        D0 = 0x30,
        D1 = 0x31,
        D2 = 0x32,
        D3 = 0x33,
        D4 = 0x34,
        D5 = 0x35,
        D6 = 0x36,
        D7 = 0x37,
        D8 = 0x38,
        D9 = 0x39,

        // Функціональні клавіші
        F1 = 0x70,
        F2 = 0x71,
        F3 = 0x72,
        F4 = 0x73,
        F5 = 0x74,
        F6 = 0x75,
        F7 = 0x76,
        F8 = 0x77,
        F9 = 0x78,
        F10 = 0x79,
        F11 = 0x7A,
        F12 = 0x7B,

        // Управління
        Escape = 0x1B,
        Tab = 0x09,
        CapsLock = 0x14,
        Shift = 0x10,
        Control = 0x11,
        Alt = 0x12,
        Space = 0x20,
        Enter = 0x0D,
        Backspace = 0x08,
        Delete = 0x2E,
        Insert = 0x2D,
        Home = 0x24,
        End = 0x23,
        PageUp = 0x21,
        PageDown = 0x22,
        Left = 0x25,
        Up = 0x26,
        Right = 0x27,
        Down = 0x28,
        LShift = 0xA0,   // VK_LSHIFT
        RShift = 0xA1,   // VK_RSHIFT
        LControl = 0xA2, // VK_LCONTROL
        RControl = 0xA3, // VK_RCONTROL
        LAlt = 0xA4,     // VK_LMENU (Left Alt)
        RAlt = 0xA5,   // VK_RMENU (Right Alt / AltGr)

        // Символи
        Oem1 = 0xBA,    // ;
        OemPlus = 0xBB, // =
        OemComma = 0xBC,// ,
        OemMinus = 0xBD,// -
        OemPeriod = 0xBE,// .
        Oem2 = 0xBF,    // /
        Oem3 = 0xC0,    // `
        Oem4 = 0xDB,    // [
        Oem5 = 0xDC,    // \
        Oem6 = 0xDD,    // ]
        Oem7 = 0xDE,    // '
        Oem8 = 0xDF,

        // NumPad
        NumPad0 = 0x60,
        NumPad1 = 0x61,
        NumPad2 = 0x62,
        NumPad3 = 0x63,
        NumPad4 = 0x64,
        NumPad5 = 0x65,
        NumPad6 = 0x66,
        NumPad7 = 0x67,
        NumPad8 = 0x68,
        NumPad9 = 0x69,
        Multiply = 0x6A,
        Add = 0x6B,
        Subtract = 0x6D,
        Decimal = 0x6E,
        Divide = 0x6F,

        // Блоки клавіш
        PrintScreen = 0x2C,
        ScrollLock = 0x91,
        Pause = 0x13
    }

    internal class HookService : IAppService
    {
        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private static bool capsLockState = false;
        private static bool needPressCaps = false;
        private static bool combination = false;
        private const int KEYEVENTF_EXTENDEDKEY = 0x1;
        private const int KEYEVENTF_KEYUP = 0x2;
        private const int VK_SHIFT = 0x10;
        private const byte VK_CAPITAL = 0x14;
        private static Dictionary<Key, string> _dictionary;
        private static PopupWindow popup;
        private static TextSnippetWindow textSnippetWindow;
        private Thread _uiThread;
        private TaskCompletionSource<bool> _readyTcs = new();
        private static int count = 0;
        private static string textInClipboard = "";
        private static int shiftCount = 0;
        private static List<(string, string)> translationOptions;
        #region SendInput structures
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern int SendInput(int nInputs, ref INPUT mi, int cbSize);
        [StructLayout(LayoutKind.Sequential)]
        internal struct INPUT
        {
            internal int type;
            internal INPUTUNION union;
        };

        [StructLayout(LayoutKind.Explicit)]
        internal struct INPUTUNION
        {
            [FieldOffset(0)]
            internal MOUSEINPUT mouseInput;
            [FieldOffset(0)]
            internal KEYBDINPUT keyboardInput;
        };

        [StructLayout(LayoutKind.Sequential)]
        internal struct MOUSEINPUT
        {
            internal int dx;
            internal int dy;
            internal int mouseData;
            internal int dwFlags;
            internal int time;
            internal IntPtr dwExtraInfo;
        };

        [StructLayout(LayoutKind.Sequential)]
        internal struct KEYBDINPUT
        {
            internal short wVk;
            internal short wScan;
            internal int dwFlags;
            internal int time;
            internal IntPtr dwExtraInfo;
        };
        #endregion

        public bool IsRunning { get; private set; }

        public Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning) return Task.CompletedTask;
            IsRunning = true;
            _uiThread = new Thread(() =>
            {
                Dispatcher.CurrentDispatcher.BeginInvoke(new Action(() =>
                {
                    popup = new PopupWindow();
                    popup.HidePopup();
                    textSnippetWindow = new TextSnippetWindow();
                    textSnippetWindow.HidePopup();
                    _readyTcs.TrySetResult(true);
                }));
                Dispatcher.Run();
            });
            _uiThread.SetApartmentState(ApartmentState.STA);
            _uiThread.IsBackground = true;
            _uiThread.Start();
            _hookID = SetHook(_proc);
            return _readyTcs.Task;
        }

        public Task StopAsync(CancellationToken token = default)
        {
            if (!IsRunning) return Task.CompletedTask;
            UnhookWindowsHookEx(_hookID);
            IsRunning = false;
            popup.Dispatcher.Invoke(popup.Close);
            System.Windows.Threading.Dispatcher.FromThread(_uiThread)?.InvokeShutdown();
            return Task.CompletedTask;
        }
        public HookService(Dictionary<Key, string> dictionary)
        {
            _dictionary = dictionary;
        }
        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule!)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode < 0) return CallNextHookEx(_hookID, nCode, wParam, lParam);

            int vkCode = Marshal.ReadInt32(lParam);

            if (wParam == (IntPtr)WM_KEYDOWN)
            {
                if (vkCode == (int)Key.CapsLock)
                {
                    capsLockState = true;
                    if (needPressCaps)
                    {
                        capsLockState = needPressCaps = false;
                        return CallNextHookEx(_hookID, nCode, wParam, lParam);
                    }
                    return (IntPtr)1;
                }
                if (capsLockState && _dictionary.TryGetValue((Key)vkCode, out string v))
                {
                    InsertText(v);
                    return (IntPtr)1;
                }
                if (vkCode == (int)Key.Space)
                {
                    if (capsLockState)
                    {
                        ShowPopup();
                        return (IntPtr)1;
                    }
                }
                if (vkCode == (int)Key.LShift)
                {
                    if (capsLockState)
                    {
                        shiftCount++;
                        if (shiftCount >= 2)
                        {
                            shiftCount = 0;
                            UpperText();
                            return (IntPtr)1;
                        }
                    }
                }
                if(vkCode == (int)Key.Tab)
                {
                    if(capsLockState)
                    {
                        combination = true;
                        textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.ShowPopup);
                        return (IntPtr)1;
                    }
                }
            }
            else if (wParam == (IntPtr)WM_KEYUP)
            {
                if (vkCode == (int)Key.CapsLock)
                {
                    shiftCount = 0;
                    if (count != 0)
                    {
                        popup.Dispatcher.Invoke(popup.HidePopup);
                        combination = false;
                        capsLockState = false;
                        try
                        {
                            int i = --count % translationOptions.Count;
                            if (translationOptions[i].Item2 != textInClipboard)
                                ClipboardHelper.EnterText(translationOptions[i].Item2);
                        }
                        catch { }
                        translationOptions.Clear();
                        textInClipboard = "";
                        count = 0;
                        return (IntPtr)1;
                    }
                    if (combination)
                    {
                        combination = false;
                        capsLockState = false;
                        textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.HidePopup);
                        return (IntPtr)1;
                    }
                    if (!combination & capsLockState)
                    {
                        needPressCaps = true;
                        ToggleCapsLock();
                        return (IntPtr)1;
                    }

                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }
        private static void ShowPopup()
        {
            popup.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (count == 0)
                {
                    popup.ShowPopup();
                    // Копіювання / читання з буфера теж краще робити асинхроно всередині UI або в Task
                    textInClipboard = ClipboardHelper.GetSelectedTextSafe();
                    translationOptions = LayoutNormalizerService.DetectLanguageGroups(textInClipboard);
                }

                try
                {
                    var res = translationOptions[count++ % translationOptions.Count];
                    popup.SetText(res.Item2, res.Item1);
                }
                catch
                {
                    popup.SetText("EMPTY");
                }
            }));

        }
        private static void UpperText()
        {
            combination = true;
            capsLockState = false;
            string text = ClipboardHelper.GetSelectedTextSafe();
            if (string.IsNullOrEmpty(text)) return;
            if (text.Any(char.IsUpper))
                ClipboardHelper.EnterText(text.ToLower());
            else
                ClipboardHelper.EnterText(text.ToUpper());
        }
        private static void InsertText(string text)
        {
            string result = (GetKeyState(VK_SHIFT) & 0x8000) != 0 ? text.ToUpper() : text.ToLower();
            combination = true;
            TextInserter.SendText(result);
            
        }
        private static void ToggleCapsLock()
        {
            keybd_event(VK_CAPITAL, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_CAPITAL, 0x45, KEYEVENTF_KEYUP, UIntPtr.Zero);      
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn,
            IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        public class TextInserter
        {
            [StructLayout(LayoutKind.Sequential)]
            struct INPUT
            {
                public uint type;
                public InputUnion U;
            }

            [StructLayout(LayoutKind.Explicit)]
            struct InputUnion
            {
                [FieldOffset(0)] public KEYBDINPUT ki;
                [FieldOffset(0)] public MOUSEINPUT mi; // для повноти
                [FieldOffset(0)] public HARDWAREINPUT hi;
            }

            [StructLayout(LayoutKind.Sequential)]
            struct KEYBDINPUT
            {
                public ushort wVk;
                public ushort wScan;
                public uint dwFlags;
                public uint time;
                public IntPtr dwExtraInfo;
            }

            [StructLayout(LayoutKind.Sequential)]
            struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public IntPtr dwExtraInfo; }
            [StructLayout(LayoutKind.Sequential)]
            struct HARDWAREINPUT { public uint uMsg, wParamL, wParamH; }

            const uint INPUT_KEYBOARD = 1;
            const uint KEYEVENTF_UNICODE = 0x0004;
            const uint KEYEVENTF_KEYUP = 0x0002;

            [DllImport("user32.dll", SetLastError = true)]
            static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

            public static void SendText(string text)
            {
                foreach (char c in text)
                {
                    INPUT down = new INPUT
                    {
                        type = INPUT_KEYBOARD,
                        U = new InputUnion
                        {
                            ki = new KEYBDINPUT
                            {
                                wVk = 0,
                                wScan = c,
                                dwFlags = KEYEVENTF_UNICODE,
                                time = 0,
                                dwExtraInfo = IntPtr.Zero
                            }
                        }
                    };

                    INPUT up = new INPUT
                    {
                        type = INPUT_KEYBOARD,
                        U = new InputUnion
                        {
                            ki = new KEYBDINPUT
                            {
                                wVk = 0,
                                wScan = c,
                                dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP,
                                time = 0,
                                dwExtraInfo = IntPtr.Zero
                            }
                        }
                    };

                    INPUT[] inputs = new INPUT[] { down, up };
                    uint sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
                    if (sent != inputs.Length)
                        throw new Exception("SendInput failed: " + Marshal.GetLastWin32Error());

                    System.Threading.Thread.Sleep(5);
                }
            }
        }
    }
}
