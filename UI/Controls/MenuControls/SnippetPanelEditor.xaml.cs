using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls.MenuControls
{
    /// <summary>
    /// Interaction logic for SnippetPanelEditor.xaml
    /// </summary>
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
