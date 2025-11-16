using Lingy.Models;
using Lingy.UI.Controls;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for SnippetsEditorPage.xaml
    /// </summary>
    /// 
    [MenuPage("SnippetPanelEditor", "Settings")]
    public partial class SnippetsEditorPage : Page
    {
        public SnippetsEditorPage()
        {
            InitializeComponent();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            TextSnippetPanel.AddButton(InputTextBox.Text);
        }
    }
}
