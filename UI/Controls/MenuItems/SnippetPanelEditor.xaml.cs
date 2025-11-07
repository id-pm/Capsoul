using System.Windows;
using System.Windows.Controls;
using Lingy.Models;

namespace Lingy.UI.Controls.MenuItems
{
    /// <summary>
    /// Interaction logic for SnippetPanelEditor.xaml
    /// </summary>

    [MenuPage("SnippetPanelEditor", "Settings")]
    public partial class SnippetPanelEditor : UserControl
    {
        public SnippetPanelEditor()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            TextSnippetPanel.AddButton(TextInput.Text);
        }
    }
}
