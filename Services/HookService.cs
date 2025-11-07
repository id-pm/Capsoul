using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Lingy.Models;

namespace Lingy
{
    internal class HookService : IAppService
    {
        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int KEYEVENTF_EXTENDEDKEY = 0x1;
        private const int KEYEVENTF_KEYUP = 0x2;

        private static bool capsLockState = false;
        private static bool needPressCaps = false;
        private static bool combination = false;
        private static bool isSnippetPanelOpened = false;
        private static Dictionary<Key, string> _dictionary;
        private static PopupWindow popup;
        private static TextSnippetWindow textSnippetWindow;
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
            _hookID = SetHook(_proc);
            Application.Current.Dispatcher.Invoke(() =>
            {
                popup = new PopupWindow();
                popup.HidePopup();
                textSnippetWindow = new TextSnippetWindow();
                textSnippetWindow.HidePopup();
            });
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken token = default)
        {
            if (!IsRunning) return Task.CompletedTask;
            UnhookWindowsHookEx(_hookID);
            IsRunning = false;
            popup.Dispatcher.Invoke(popup.Close);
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
                    if (capsLockState)
                    {
                        isSnippetPanelOpened = true;
                        textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.ShowPopup);
                        return (IntPtr)1;
                    }
                }
                if (isSnippetPanelOpened && ( vkCode == (int)Key.Left || vkCode == (int)Key.Right || vkCode == (int)Key.Up || vkCode == (int)Key.Down))
                {
                    textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.Pressed, (Key)vkCode);
                    return (IntPtr)1;
                }
                if(isSnippetPanelOpened && vkCode == (int)Key.Enter)
                {
                    textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.Enter);
                    return (IntPtr)1;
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
                                ClipboardHelper.PasteText(translationOptions[i].Item2);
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
                        return (IntPtr)1;
                    }
                    if(isSnippetPanelOpened)
                    {
                        isSnippetPanelOpened = false;
                        capsLockState = false;
                        textSnippetWindow.Dispatcher.Invoke(textSnippetWindow.HidePopup);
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
                    textInClipboard = ClipboardHelper.GetSelectedText();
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
            string text = ClipboardHelper.GetSelectedText();
            if (string.IsNullOrEmpty(text)) return;
            if (text.Any(char.IsUpper))
                ClipboardHelper.PasteText(text.ToLower());
            else
                ClipboardHelper.PasteText(text.ToUpper());
        }
        private static void InsertText(string text)
        {
            string result = (GetKeyState((int)Key.Shift) & 0x8000) != 0 ? text.ToUpper() : text.ToLower();
            combination = true;
            ClipboardHelper.PasteText(result);
            
        }
        private static void ToggleCapsLock()
        {
            keybd_event((int)Key.CapsLock, 0x45, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event((int)Key.CapsLock, 0x45, KEYEVENTF_KEYUP, UIntPtr.Zero);      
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
    }
}
