using Lingy.UI.Controls;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;


namespace Lingy
{
    public class TextSnippetWindow : CWindow
    {
        public TextSnippetWindow()
        {
            
#if DEBUG
            //Background = System.Windows.Media.Brushes.RosyBrown;
            //AllowsTransparency = false;
            //WindowStyle = System.Windows.WindowStyle.ToolWindow;
#endif
            TextSnippetPanel panel = new();
            Content = panel;
            panel.OnClick += Button_OnClick;
        }

        private void Button_OnClick(object sender, string e)
        {
            HookService.TextInserter.SendText(e);
        }

        public void ShowPopup()
        {
            Show();
            SetPositionNearCursor();
        }

        public void HidePopup()
        {
            Hide();
        }
    }
}
