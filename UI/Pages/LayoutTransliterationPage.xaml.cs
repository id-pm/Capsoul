using Lingy.ff;
using Lingy.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class LayoutTransliterationPage : Page, ITutorialProvider, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        private LayoutPairs _selectedLayout;
        public LayoutPairs SelectedLayout
        {
            get => _selectedLayout;
            set
            {
                if (_selectedLayout != value)
                {
                    _selectedLayout = value;
                    OnPropertyChanged(nameof(SelectedLayout));
                    OnLayoutSelected();
                }
            }
        }

        private void OnLayoutSelected()
        {
            int mainLayout = SelectedLayout.BaseLayoutIndex;
            int compareLayout = SelectedLayout.СompareLayoutIndex;
            bool needSwap = CheckBoxToggle.IsChecked ?? false;
            if (needSwap)
            {
                (compareLayout, mainLayout) = (mainLayout, compareLayout);
            }
            var keys = GetMissingLowerSymbols(mainLayout, compareLayout);
            foreach (var section in keyboardBinder.Sections)
                foreach (var row in section.Rows)
                    foreach (var key in row.Keys)
                    {
                        if (keys.Any(x => x.VkCode == (uint)key.Key))
                        {
                           key.Label = keys.FirstOrDefault(x => x.VkCode == (uint)key.Key).Symbol.ToString();
                        }
                        else if (key.Key == Models.Key.CapsLock) continue;
                        else key.Label = "";
                    }
        }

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

        private void CheckBoxToggleCheck(object sender, RoutedEventArgs e)
        {
            OnLayoutSelected();
        }
    }
}
