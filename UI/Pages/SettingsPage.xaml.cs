using Capsoul.Models;
using Capsoul.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Capsoul.UI.Pages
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
            AppState.Instance.PropertyChanged += Instance_PropertyChanged;
        }

        private void Instance_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(AppState.AutoStart))
            {
                string AppName = "Capsoul";
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(
                       @"Software\Microsoft\Windows\CurrentVersion\Run",
                       writable: true);

                if (key == null) return;

                if (AppState.Instance.AutoStart)
                {
                    string AutoStartArgument = "--silent";
                    string exePath = Environment.ProcessPath!;

                    key.SetValue(AppName, $"\"{exePath}\" {AutoStartArgument}");
                }
                else
                {
                    key.DeleteValue(AppName, false);
                }
            }
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return [];
        }

        private void LangComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LocalizationService.SetLanguage(LangComboBox.SelectedItem.ToString());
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
