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
        private static readonly Lazy<HookService> _instance =
        new(() => new HookService());
        public static HookService Instance => _instance.Value;

        private LowLevelKeyboardProc _proc = HookCallback;
        private IntPtr _hookID = IntPtr.Zero;
        private bool _capsLockState = false;
        private bool _combination = false;
        private bool _isSnippetPanelOpened = false;

        private static PopupWindow _popup;
        private static TextSnippetWindow _textSnippetWindow;

        private int _count = 0;
        private string _textInClipboard = "";
        private int _shiftCount = 0;
        private int _altCount = 0;
        private List<(string, string)> _translationOptions;
        private bool AltPressed => _altCount > 0;

        #region IAppService
        public bool IsRunning { get; private set; }
        public Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning) return Task.CompletedTask;
            IsRunning = true;
            _hookID = SetHook(_proc);
            Application.Current.Dispatcher.Invoke(() =>
            {
                _popup = new PopupWindow();
                _popup.Hide();
                _textSnippetWindow = new TextSnippetWindow();
                _textSnippetWindow.Hide();
            });
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken token = default)
        {
            if (!IsRunning) return Task.CompletedTask;
            UnhookWindowsHookEx(_hookID);
            IsRunning = false;
            _popup.Dispatcher.Invoke(_popup.Close);
            return Task.CompletedTask;
        }
        #endregion
        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            IntPtr hookID = Instance._hookID;
            if (nCode < 0) return CallNextHookEx(hookID, nCode, wParam, lParam);

            KBDLLHOOKSTRUCT kbd;
            try
            {
                kbd = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
            }
            catch
            {
                return CallNextHookEx(hookID, nCode, wParam, lParam);
            }

            // Ignore injected keystrokes to prevent recursion.
            bool injected = (kbd.flags & LLKHF_INJECTED) != 0;
            if (injected) return CallNextHookEx(hookID, nCode, wParam, lParam);

            int vkCode = Marshal.ReadInt32(lParam);

            if (wParam == (IntPtr)WM_KEYDOWN)
            {
                if(Instance.HandleKeyDown(vkCode)) return (IntPtr)1;
            }
            else if(wParam == (IntPtr)WM_SYSKEYDOWN)
            {
                if(Instance.HandleSysKeyDown(vkCode)) return (IntPtr)1;
            }
            else if (wParam == (IntPtr)WM_KEYUP)
            {
                if (Instance.HandleKeyUp(vkCode)) return (IntPtr)1;
            }

            return CallNextHookEx(hookID, nCode, wParam, lParam);
        }
        #region Hook & Handlers
        private bool HandleKeyDown(int vkCode)
        {
            if (vkCode == (int)Key.CapsLock)
            {
                _capsLockState = true;
                return true;
            }
            if (_capsLockState == false) return false;

            // If key has binding
            if (AppState.Bindings.TryGetValue(vkCode, out BindDictionary.TextPair pair))
            {
                InsertText(pair.Main);
                return true;
            }
            if (vkCode == (int)Key.Space)
            {
                ShowPopup();
                return true;
            }
            if (vkCode == (int)Key.LShift)
            {
                _shiftCount++;
                if (_shiftCount >= 2)
                {
                    _shiftCount = 0;
                    UpperText();
                    return true;
                }
            }
            if (vkCode == (int)Key.Tab)
            {
                _isSnippetPanelOpened = true;
                _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Show);
                return true;
            }

            // When snippet panel open handle arrow keys and Enter
            if (_isSnippetPanelOpened && (vkCode == (int)Key.Left || vkCode == (int)Key.Right || vkCode == (int)Key.Up || vkCode == (int)Key.Down))
            {
                _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Pressed, (Key)vkCode);
                return true;
            }
            if (_isSnippetPanelOpened && vkCode == (int)Key.Enter)
            {
                _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Enter);
                return true;
            }
            return false;
        }
        private bool HandleSysKeyDown(int vkCode)
        {
            if (vkCode == (int)Key.LAlt && _capsLockState)
            {
                _altCount++;
                return true;
            }
            if (AppState.Bindings.TryGetValue(vkCode, out BindDictionary.TextPair pair))
            {
                if (AppState.Instance.AltMode && AltPressed)
                {
                    InsertText(pair.Alt);
                }
                return true;
            }
            return false;
        }
        private bool HandleKeyUp(int vkCode)
        {
            if (vkCode == (int)Key.LAlt)
            {
                if (AltPressed)
                {
                    return true;
                }
            }
            if (vkCode == (int)Key.CapsLock)
            {
                _shiftCount = 0;
                _altCount = 0;
                if ((GetAsyncKeyState((int)Key.LAlt) & 0x8000) != 0)
                    keybd_event(0x12, 0, KEYEVENTF_KEYUP, 0);
                if (_count != 0)
                {
                    _popup.Dispatcher.BeginInvoke(_popup.Hide);
                    _combination = false;
                    _capsLockState = false;
                    try
                    {
                        int i = --_count % _translationOptions.Count;
                        if (_translationOptions[i].Item2 != _textInClipboard)
                            ClipboardHelper.PasteText(_translationOptions[i].Item2);
                        if (AppState.Instance.ToggleLang)
                        {
                            var lang = _translationOptions[i].Item1.Split(',')[0];
                            KeyboardLayoutNormalizerService.SetLayoutByIso(lang);
                        }
                    }
                    catch { }
                    _translationOptions.Clear();
                    _textInClipboard = "";
                    _count = 0;
                    return true;
                }
                if (_combination)
                {
                    _combination = false;
                    _capsLockState = false;
                    return true;
                }
                if (_isSnippetPanelOpened)
                {
                    _isSnippetPanelOpened = false;
                    _capsLockState = false;
                    _textSnippetWindow.Dispatcher.Invoke(_textSnippetWindow.Hide);
                    return true;
                }
                if (!_combination & _capsLockState)
                {
                    ToggleCapsLock();
                    return true;
                }
            }
            return false;
        }
        #endregion
        private void ShowPopup()
        {
            _popup.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (_count == 0)
                {
                    _popup.Show();
                    _textInClipboard = ClipboardHelper.GetSelectedText();
                    _translationOptions = KeyboardLayoutNormalizerService.DetectLanguageGroups(_textInClipboard);
                }

                try
                {
                    var res = _translationOptions[_count++ % _translationOptions.Count];
                    _popup.SetText(res.Item2, res.Item1);
                }
                catch
                {
                    _popup.SetText("");
                }
            }));

        }
        private void UpperText()
        {
            _combination = true;
            _capsLockState = false;
            string text = ClipboardHelper.GetSelectedText();
            if (string.IsNullOrEmpty(text)) return;
            if (text.Any(char.IsUpper))
                ClipboardHelper.PasteText(text.ToLower());
            else
                ClipboardHelper.PasteText(text.ToUpper());
        }
        private void InsertText(string text)
        {
            string result = (GetKeyState((int)Key.Shift) & 0x8000) != 0 ? text.ToUpper() : text.ToLower();
            _combination = true;
            ClipboardHelper.PasteText(result);
            
        }
    }
}
