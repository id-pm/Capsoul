using Lingy.UI.Controls;
using System.Diagnostics;
using System.Windows.Controls;

namespace Lingy
{
    public class TextSnippetWindow : CWindow
    {
        private TextSnippetPanel _panel = new();
        public TextSnippetWindow()
        {
            
#if DEBUG
            //Background = System.Windows.Media.Brushes.RosyBrown;
            //AllowsTransparency = false;
            //WindowStyle = System.Windows.WindowStyle.ToolWindow;
#endif
            Content = _panel;
            _panel.OnClick += Button_OnClick;
        }

        private void Button_OnClick(object sender, string e)
        {
            ClipboardHelper.PasteText(e);
        }

        public void ShowPopup()
        {
            Show();
            SetPositionNearCursor();
        }

        public void HidePopup()
        {
            _panel.Unselect();
            Hide();
        }

        public void Pressed(Key key)
        {
            _panel.HandleArrowNavigation(key);
        }
        public void Enter()
        {
            _panel.Enter();
        }
    }
}
