using Lingy.Models;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>

    [MenuPage("Settings", Panel = 1)]
    public partial class SettingsPage : Page, ITutorialProvider
    {
        public SettingsPage()
        {
            InitializeComponent();
            ThemeComboBox.Items.Add("Light");
            ThemeComboBox.Items.Add("Dark");
            ThemeComboBox.SelectedIndex = ThemeComboBox.Items.IndexOf(AppState.Instance.Theme);
            ThemeComboBox.SelectionChanged += ThemeComboBox_SelectionChanged;
            LangComboBox.Items.Add("en");
            LangComboBox.Items.Add("uk");
            LangComboBox.SelectedIndex = LangComboBox.Items.IndexOf(AppState.Instance.Lang);
            LangComboBox.SelectionChanged += LangComboBox_SelectionChanged;
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            throw new System.NotImplementedException();
        }

        private void LangComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loc.SetLanguage(LangComboBox.SelectedItem.ToString());
        }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Application.Current.Resources.MergedDictionaries[0].Source.OriginalString.Contains("Dark"))
                ThemeManager.ApplyTheme("Light");
            else
                ThemeManager.ApplyTheme("Dark");
        }
    }
}
