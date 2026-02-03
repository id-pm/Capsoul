using Capsoul.Models;
using Capsoul.Services;
using Capsoul.UI.Controls;

namespace Capsoul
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
            ClipboardService.PasteText(e);
        }

        public void Pressed(Key key)
        {
            if(key == Key.Enter)
                _panel.Enter();
            else
                _panel.HandleArrowNavigation(key);
        }
    }
}
