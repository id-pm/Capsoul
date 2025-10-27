using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls.MenuControls
{
    /// <summary>
    /// Interaction logic for TextSnippetPanel.xaml
    /// </summary>
    public partial class TextSnippetPanel : UserControl
    {
        public TextSnippetPanel()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
           // Menu.AddButton(TextInput.Text);
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            //Menu.RemoveButton();
        }
    }
}
