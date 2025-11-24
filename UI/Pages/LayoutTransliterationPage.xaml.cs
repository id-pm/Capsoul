using Lingy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for LayoutTransliterationPage.xaml
    /// </summary>
    [MenuPage("LayoutTransliteration", "Settings")]
    public partial class LayoutTransliterationPage : Page
    {
        public LayoutTransliterationPage()
        {
            InitializeComponent();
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
    }
}
