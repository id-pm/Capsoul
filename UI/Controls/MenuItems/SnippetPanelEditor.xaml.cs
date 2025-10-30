using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls.MenuItems
{
    /// <summary>
    /// Interaction logic for SnippetPanelEditor.xaml
    /// </summary>

    [MenuPage("Snippet Panel Editor", "Settings")]
    public partial class SnippetPanelEditor : UserControl
    {
        public SnippetPanelEditor()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
           TSPanel.AddButton(TextInput.Text);
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            TSPanel.RemoveButton();
        }
    }
}
