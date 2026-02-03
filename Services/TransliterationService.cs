using Capsoul.Models;
using System;
using System.Collections.Generic;

namespace Capsoul.Services;

class TransliterationService: AbstractHandler
{
    private readonly PopupWindow _popup;
    private int _spaceCount = 0;
    private int _shiftCount = 0;
    private string _textInClipboard = "";
    private bool _isPopupOpened = false;
    private List<(string iso, string text)> _translationOptions;
    public TransliterationService(HookService hook) : base(hook, nameof(AppState.Instance.TranslitState))
    {
        _popup = new PopupWindow();
        _popup.Hide();
    }
    protected override bool OnKeyDown(ref KeyEvent e)
    {
        if (e.VkCode == (int)Key.Space)
        {
            if (_isPopupOpened) return true;
            _popup.Dispatcher.BeginInvoke(new Action(() =>
            {
                _popup.Show();
                _textInClipboard = ClipboardService.GetSelectedText();
                _translationOptions = KeyboardLayoutNormalizerService.DetectLanguageGroups(_textInClipboard);
            }));
            _spaceCount = 0;
            _isPopupOpened = true;
            return true;
        }
        if (e.VkCode == (int)Key.LShift)
        {
            if (++_shiftCount >= 2)
            {
                _shiftCount = 0;
                UpperText();
                return true;
            }
        }
        return false;
    }
    protected override bool OnKeyUp(ref KeyEvent e)
    {
        if (!_isPopupOpened)
            return false;

        if (e.VkCode == (int)Key.Space)
        {
            _popup.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    var res = _translationOptions[_spaceCount++ % _translationOptions.Count];
                    if (_textInClipboard == res.text)
                        res = _translationOptions[_spaceCount++ % _translationOptions.Count];
                    _popup.SetText(res.text, res.iso);
                }
                catch
                {
                    _popup.SetText("");
                }
            }));
            return true;
        }
        if (e.VkCode == (int)Key.CapsLock)
        {
            _popup.Dispatcher.BeginInvoke(_popup.Hide);
            try
            {
                int i = --_spaceCount % _translationOptions.Count;
                if (_translationOptions[i].Item2 != _textInClipboard)
                    ClipboardService.PasteText(_translationOptions[i].Item2);
                if (AppState.Instance.ToggleLang)
                {
                    var lang = _translationOptions[i].Item1.Split(',')[0];
                    KeyboardLayoutNormalizerService.SetLayoutByIso(lang);
                }
            }
            catch { }
            _translationOptions.Clear();
            _textInClipboard = "";
            _spaceCount = 0;
            _shiftCount = 0;
            _isPopupOpened = false;
            return true;
        }
        
        return false;
    }
    private static void UpperText()
    {
        string text = ClipboardService.GetSelectedText();

        if (string.IsNullOrEmpty(text))
            return;

        int length = text.Length;

        if (length == 1)
        {
            char c = text[0];
            ClipboardService.PasteText(
                char.IsUpper(c)
                    ? char.ToLower(c).ToString()
                    : char.ToUpper(c).ToString()
            );
            return;
        }

        int limit = length < 5 ? length : 5;
        int diff = 0;

        for (int i = 1; i < limit; i++)
        {
            char c = text[i];

            if (char.IsUpper(c)) diff++;
            else if (char.IsLower(c)) diff--;
        }

        ClipboardService.PasteText(
            diff > 0
                ? text.ToLower()
                : text.ToUpper()
        );
    }
}
