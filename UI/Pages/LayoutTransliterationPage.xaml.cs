using Lingy.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static Lingy.KeyboardLayoutNormalizerService;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for LayoutTransliterationPage.xaml
    /// </summary>
    [MenuPage("Transliteration", "TranslateIcon", nameof(AppState.Instance.TranslitState))]
    public partial class LayoutTransliterationPage : Page, ITutorialProvider
    {

        public ObservableCollection<LayoutPairs> Layouts { get; set; } = [];
        public LayoutTransliterationPage()
        {
            InitializeComponent();
            var f = InputLanguageManager.Current.AvailableInputLanguages;
            Layouts = GetLayoutPairs();
            DataContext = this;
            PopupWindow _popup = new(true);
            _popup.SetText("Lorem ipsum dolor sit amet, consectetur adipiscing elit,\nsed do eiusmod tempor incididunt ut labore et dolore magna aliqua.");
            var content = _popup.Content as UIElement;
            _popup.Content = null;
            Demo.Children.Add(content);
        }
        private void SwitchSelected_Click(object sender, RoutedEventArgs e)
        {

        }
        private void DisplayModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AppState.Instance.TranslitDisplayMode = (WindowPositionMode)(DisplayModeComboBox.SelectedItem as ComboBoxItem).Tag;
        }

        private void DisplayModeComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            var dm = AppState.Instance.TranslitDisplayMode;
            DisplayModeComboBox.SelectedItem = DisplayModeComboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i => (WindowPositionMode)i.Tag == dm);
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return new List<TutorialStep>();
            //throw new System.NotImplementedException();
        }
    }
}
