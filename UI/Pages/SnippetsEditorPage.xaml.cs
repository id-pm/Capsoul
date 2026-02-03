using Capsoul.Models;
using Capsoul.UI.Controls;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Capsoul.UI.Pages
{
    /// <summary>
    /// Interaction logic for SnippetsEditorPage.xaml
    /// </summary>
    /// 
    [MenuPage("SnippetPanelEditor", "SnippetPanel", nameof(AppState.Instance.SnippetPanelState))]
    public partial class SnippetsEditorPage : Page, ITutorialProvider
    {
        public SnippetsEditorPage()
        {
            InitializeComponent();
        }
        private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(e.OriginalSource is TextBox))
                System.Windows.Input.Keyboard.ClearFocus();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            TextSnippetPanel.AddButton(NewButton.Content.ToString());
            NewButton.Content = NewButton.Tag;
        }
        private void EditBox_GotKeyboardFocus(object sender, RoutedEventArgs e)
        {
            var tb = (TextBox)sender;
            if(tb.Text == NewButton.Tag as string)
                NewButton.Content = "";
        }

        private void EditBox_LostKeyboardFocus(object sender, RoutedEventArgs e)
        {
            var tb = (TextBox)sender;
            if(string.IsNullOrEmpty(tb.Text))
                NewButton.Content = NewButton.Tag as string;
            else
                NewButton.Content = tb.Text;
        }

        private void DisplayModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AppState.Instance.SnippetDisplayMode = (WindowPositionMode)(DisplayModeComboBox.SelectedItem as ComboBoxItem).Tag;
        }

        private void DisplayModeComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            var dm = AppState.Instance.SnippetDisplayMode;
            DisplayModeComboBox.SelectedItem = DisplayModeComboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i => (WindowPositionMode)i.Tag == dm);
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return new Tutorial.TutorialBuilder("SnippetsEditorPage")
                .Step()
                .Step(AddSnippetPanel)
                .Step(TSPanel)
                .Step(TSPanel)
                .Step([AappearanceChangePanel, TSPanel], mode: TutorialHighlightMode.IndividualTargets)
                .Step(DisplayModePanel)
                .Step()
                .Build();
        }
    }
}
