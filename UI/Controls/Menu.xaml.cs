using System;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls
{
    /// <summary>
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class MenuControl : UserControl
    {
        public event EventHandler ToggleMenuClicked;
        public event EventHandler<string> MenuOptionSelected;
        private Button _activeButton;
        public MenuControl()
        {
            InitializeComponent();
        }
        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            //if (Application.Current.Resources.MergedDictionaries[0].Source.OriginalString.Contains("Dark"))
            //    ThemeManager.ApplyTheme("Light");
            //else
            //    ThemeManager.ApplyTheme("Dark");
            ToggleMenuClicked?.Invoke(this, EventArgs.Empty);
        }
        private void SelectMenuOption(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string option = btn.Content?.ToString();
            if (!string.IsNullOrEmpty(option))
            {
                MenuOptionSelected?.Invoke(this, option);
                if (_activeButton != null)
                    _activeButton.Tag = null;
                _activeButton = btn;
                btn.Tag = "Active";
            }
        }
    }
}
