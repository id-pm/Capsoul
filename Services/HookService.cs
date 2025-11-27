using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Lingy.Models;
using static Lingy.Win32;

namespace Lingy
{
    internal class HookService : IAppService
    {
        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private static bool capsLockState = false;
        private static bool combination = false;
        private static bool isSnippetPanelOpened = false;
        private static PopupWindow popup;
        private static TextSnippetWindow textSnippetWindow;
        private static int count = 0;
        private static string textInClipboard = "";
        private static int shiftCount = 0;
        private static int altCount = 0;
        private static List<(string, string)> translationOptions;

        public bool IsRunning { get; private set; }
        private static bool AltPressed => altCount > 0;

        public Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning) return Task.CompletedTask;
            IsRunning = true;
            _hookID = SetHook(_proc);
            Application.Current.Dispatcher.Invoke(() =>
            {
                popup = new PopupWindow();
                popup.Hide();
                textSnippetWindow = new TextSnippetWindow();
                textSnippetWindow.Hide();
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

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            KBDLLHOOKSTRUCT kbd = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
            bool injected = (kbd.flags & LLKHF_INJECTED) != 0;
            if (injected)
                return CallNextHookEx(_hookID, nCode, wParam, lParam);

            if (nCode < 0) return CallNextHookEx(_hookID, nCode, wParam, lParam);

            int vkCode = Marshal.ReadInt32(lParam);

            if (wParam == (IntPtr)WM_KEYDOWN)
            {
                if (vkCode == (int)Key.CapsLock)
                {
                    capsLockState = true;
                    return (IntPtr)1;
                }
                if (capsLockState == false) return CallNextHookEx(_hookID, nCode, wParam, lParam);
                
                if (AppState.Bindings.TryGetValue(vkCode, out BindDictionary.TextPair pair))
                {
                    InsertText(pair.Main);
                    return (IntPtr)1;
                }
                if (vkCode == (int)Key.Space)
                {
                    ShowPopup();
                    return (IntPtr)1;
                }
                if (vkCode == (int)Key.LShift)
                {
                    shiftCount++;
                    if (shiftCount >= 2)
                    {
                        shiftCount = 0;
                        UpperText();
                        return (IntPtr)1;
                    }
                }
                if(vkCode == (int)Key.Tab)
                {
                    isSnippetPanelOpened = true;
                    textSnippetWindow.Dispatcher.BeginInvoke(textSnippetWindow.Show);
                    return (IntPtr)1;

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
            else if(wParam == (IntPtr)WM_SYSKEYDOWN)
            {
                if (vkCode == (int)Key.LAlt && capsLockState)
                {
                    altCount++;
                    return (IntPtr)1;
                }
                if (AppState.Bindings.TryGetValue(vkCode, out BindDictionary.TextPair pair))
                {
                    if (AppState.Instance.AltMode && AltPressed)
                    {
                        InsertText(pair.Alt);
                    }
                    return (IntPtr)1;
                }
            }
            else if (wParam == (IntPtr)WM_KEYUP)
            {
                if (vkCode == (int)Key.LAlt)
                {
                    if (AltPressed)
                    {
                        return (IntPtr)1;
                    }
                }
                if (vkCode == (int)Key.CapsLock)
                {
                    shiftCount = 0;
                    altCount = 0;
                    if ((GetAsyncKeyState((int)Key.LAlt) & 0x8000) != 0)
                        keybd_event(0x12, 0, KEYEVENTF_KEYUP, 0);
                    if (count != 0)
                    {
                        popup.Dispatcher.Invoke(popup.Hide);
                        combination = false;
                        capsLockState = false;
                        try
                        {
                            int i = --count % translationOptions.Count;
                            if (translationOptions[i].Item2 != textInClipboard)
                                ClipboardHelper.PasteText(translationOptions[i].Item2);
                            if (AppState.Instance.ToggleLang)
                            {
                                var lang = translationOptions[i].Item1.Split(',')[0];
                                KeyboardLayoutNormalizerService.SetLayoutByIso(lang);
                            }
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
                        textSnippetWindow.Dispatcher.Invoke(textSnippetWindow.Hide);
                        return (IntPtr)1;
                    }
                    if (!combination & capsLockState)
                    {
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
                    popup.Show();
                    textInClipboard = ClipboardHelper.GetSelectedText();
                    translationOptions = KeyboardLayoutNormalizerService.DetectLanguageGroups(textInClipboard);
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
    }
}
