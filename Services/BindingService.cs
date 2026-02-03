using Capsoul.Models;
using BD = Capsoul.Services.BindDictionaryService;

namespace Capsoul.Services;

class BindingService(HookService hook) : AbstractHandler(hook, nameof(AppState.Instance.KeyboardBindState))
{
    private int? _lastVkCode = null;
    private bool _altPressed = false;

    protected override bool OnKeyUp(ref KeyEvent e)
    {
        if(e.VkCode == (int)Key.CapsLock)
            _altPressed = false;

        if(_lastVkCode != null)
        {
            _lastVkCode = null;
            return true;
        }
        return false;
    }
    protected override bool OnKeyDown(ref KeyEvent e)
    {
        if (BD.Instance[e.VkCode] is TextPair pair)
        {
            InsertText(pair.Main);
            _lastVkCode = e.VkCode;
            return true;
        }
        return false;
    }
    protected override bool OnSysKeyDown(ref KeyEvent e)
    {
        if(!AppState.Instance.AltMode) return false;

        if (e.VkCode == (int)Key.LAlt)
        {
            _altPressed = true;
            return true;
        }

        if (BD.Instance[e.VkCode] is TextPair pair)
        {
            if (_altPressed)
            {
                InsertText(pair.Alt);
            }
            return true;
        }
        return false;
    }
    protected override bool OnSysKeyUp(ref KeyEvent e)
    {
        if (!AppState.Instance.AltMode) return false;
        if (_altPressed)
        {
            _altPressed = false;
            return true;
        }
        return false;
    }
    private static void InsertText(string text)
    {
        string result = (Win32.Keyboard.GetKeyState((int)Key.Shift) & 0x8000) != 0 ? text.ToUpper() : text;
        ClipboardService.PasteText(result);
    }
}
