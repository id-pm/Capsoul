using Lingy.Models;
using Lingy.UI.Controls;

namespace Lingy
{
    public class TextSnippetWindow : CWindow
    {
        private TextSnippetPanel _panel = new();
        public TextSnippetWindow()
        {
            PositionMode = AppState.Instance.SnippetDisplayMode;
            AppState.Instance.PropertyChanged += Instance_PropertyChanged;
#if DEBUG
            //Background = System.Windows.Media.Brushes.RosyBrown;
            //AllowsTransparency = false;
            //WindowStyle = System.Windows.WindowStyle.ToolWindow;
#endif
            Content = _panel;
            _panel.OnClick += Button_OnClick;
        }

        private void Instance_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(AppState.Instance.SnippetDisplayMode))
            {
                PositionMode = AppState.Instance.SnippetDisplayMode;
            }
        }
        public override void Hide()
        {
            _panel.Unselect();
            base.Hide();
        }
        private void Button_OnClick(object sender, string e)
        {
            ClipboardHelper.PasteText(e);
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
