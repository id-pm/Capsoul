using Capsoul.Models;
using System.ComponentModel;
using System.Windows;

namespace Capsoul.Services;

class SnippetPanelService : AbstractHandler
{
    private static TextSnippetWindow _textSnippetWindow;
    private bool _isSnippetPanelOpened = false;

    public SnippetPanelService(HookService hook) : base(hook, nameof(AppState.Instance.SnippetPanelState))
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            _textSnippetWindow = new TextSnippetWindow();
            _textSnippetWindow.Hide();
        });
    }

    protected override bool OnKeyDown(ref KeyEvent e)
    {
        if (!_isSnippetPanelOpened && e.VkCode != (int)Key.Tab)
            return false;

        switch (e.VkCode)
        {
            case (int)Key.Left:
            case (int)Key.Right:
            case (int)Key.Up:
            case (int)Key.Down:
            case (int)Key.Enter:
                _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Pressed, (Key)e.VkCode);
                return true;

            case (int)Key.Tab:
                if (_isSnippetPanelOpened) return true;
                _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Show);
                _isSnippetPanelOpened = true;
                return true;
        }
        return false;
    }
    protected override bool OnKeyUp(ref KeyEvent e)
    {
        if (!_isSnippetPanelOpened)
            return false;

        if (e.VkCode == (int)Key.CapsLock)
        {
            _textSnippetWindow.Dispatcher.BeginInvoke(_textSnippetWindow.Hide);
            _isSnippetPanelOpened = false;
            return true;
        }
        return false;
    }
}
