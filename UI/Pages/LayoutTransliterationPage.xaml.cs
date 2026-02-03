using Capsoul.Models;
using Capsoul.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using static Capsoul.Services.KeyboardLayoutNormalizerService;
using Loc = Capsoul.Services.LocalizationService;
using BD = Capsoul.Services.BindDictionaryService;

namespace Capsoul.UI.Pages
{
    /// <summary>
    /// Interaction logic for LayoutTransliterationPage.xaml
    /// </summary>
    [MenuPage("Transliteration", "Translit", nameof(AppState.Instance.TranslitState))]
    public partial class LayoutTransliterationPage : Page, ITutorialProvider, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public LayoutTransliterationPage()
        {
            InitializeComponent();
            Layouts = GetLayoutPairs();
            DataContext = this;
            PopupWindow _popup = new(true);
            _popup.SetText(Loc.Get("ThisIsDemo"));
            var content = _popup.Content as UIElement;
            _popup.Content = null;
            Demo.Children.Add(content);
        }
        private bool UseСompareLayoutLikeMain => CheckBoxToggle.IsChecked ?? false;

        private LayoutPairs _selectedLayout;
        public LayoutPairs SelectedLayout
        {
            get => _selectedLayout;
            set
            {
                if (_selectedLayout == value) return;
                _selectedLayout = value;
                OnPropertyChanged(nameof(SelectedLayout));
                OnLayoutSelected();
            }
        }
        private bool _hasAssignedKeys = false;

        public bool HasAssignedKeys
        {
            get => _hasAssignedKeys;
            set
            {
                if (_hasAssignedKeys == value) return;
                _hasAssignedKeys = value;
                OnPropertyChanged(nameof(HasAssignedKeys));
            }
        }
        public string LayoutNameForRemoval => UseСompareLayoutLikeMain ? SelectedLayout?.BaseLayoutISO : SelectedLayout?.СompareLayoutISO;

        private bool _isNeedRemoveLayout;
        public bool IsNeedRemoveLayout
        {
            get => _isNeedRemoveLayout;
            set
            {
                if (_isNeedRemoveLayout == value) return;
                _isNeedRemoveLayout = value;
                OnPropertyChanged(nameof(IsNeedRemoveLayout));
            }
        }
        private AdditionKeysMethod _additionKeysMethod = AdditionKeysMethod.Alt;
        public AdditionKeysMethod AdditionMethod
        {
            get => _additionKeysMethod;
            set
            {
                if(_additionKeysMethod == value) return;
                _additionKeysMethod = value;
                OnPropertyChanged(nameof(AdditionMethod));
            }
        }
        private List<LayoutDifferenceEntry> missingKeys = [];
        public string MissingKeysText
        {
            //get => $"[ {string.Join(" ] [ ", missingKeys.Select(k => k.Symbol))} ]";
            get => string.Join("   ", missingKeys.Select(k => k.Symbol));
        }

        private void OnLayoutSelected()
        {
            if (SelectedLayout == null) return;

            int mainLayout = SelectedLayout.BaseLayoutIndex;
            int compareLayout = SelectedLayout.СompareLayoutIndex;
            if (UseСompareLayoutLikeMain)
            {
                (compareLayout, mainLayout) = (mainLayout, compareLayout);
            }
            OnPropertyChanged(nameof(LayoutNameForRemoval));
            missingKeys = GetMissingLowerSymbols(mainLayout, compareLayout);
            int assignedCount = 0;

            foreach (var section in keyboardBinder.Sections)
                foreach (var row in section.Rows)
                    foreach (var key in row.Keys)
                    {
                        int keyCode = (int)key.Key;
                        var missingkey = missingKeys.FirstOrDefault(x => x.VkCode == keyCode);
                        if (missingkey != null)
                        {
                            if (BD.Instance[keyCode] is TextPair pair)
                            {
                                if ($"{missingkey.Symbol}" == pair.Main)
                                {
                                    key.Label = "";
                                    key.IsAssigned = false;
                                    continue;
                                }
                                else
                                {
                                    key.IsAssigned = true;
                                    assignedCount++;
                                }
                            }
                            key.Label = missingkey.Symbol.ToString();
                        }
                        else if (key.Key == Models.Key.CapsLock) continue;
                        else
                        {
                            key.Label = "";
                            key.IsAssigned = false;
                        }
                    }
            HasAssignedKeys = assignedCount != 0;
            OnPropertyChanged(nameof(MissingKeysText));
        }

        public ObservableCollection<LayoutPairs> Layouts { get; set; } = [];
        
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
            return new Tutorial.TutorialBuilder("LayoutTransliterationPage")
                .Step()
                .Step(OpenCombinationPanel)
                .Step(Demo)
                .Step([Demo, SizeSlider], mode: TutorialHighlightMode.IndividualTargets)
                .Step(ChangeLangTranslit)
                .Step(DisplayModePanel)
                .Step(ChangeCaseCombinationPanel)
                .Step()
                .Build();
        }

        private void CheckBoxToggleCheck(object sender, RoutedEventArgs e)
        {
            OnLayoutSelected();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddKeysInLayout(missingKeys, AdditionMethod);
            if (IsNeedRemoveLayout)
            {
                DeleteLayout(UseСompareLayoutLikeMain ? SelectedLayout.BaseLayoutIndex : SelectedLayout.СompareLayoutIndex);
                Layouts = GetLayoutPairs();
            }
            SelectedLayout = null;
        }
        private void StartHighlightAnimation()
        {
            HighlightRect.Width = 0;

            double targetWidth = HighlightText.ActualWidth + 8;
            int animDuration = 3000;
            int pauseDuration = 2000;

            var animation = new DoubleAnimation
            {
                From = 0,
                To = targetWidth,
                Duration = TimeSpan.FromMilliseconds(animDuration),
                BeginTime = TimeSpan.Zero,
                FillBehavior = FillBehavior.Stop
            };

            var pause = new DoubleAnimation
            {
                From = targetWidth,
                To = targetWidth,
                Duration = TimeSpan.FromMilliseconds(pauseDuration),
                BeginTime = TimeSpan.FromMilliseconds(animDuration)
            };

            var storyboard = new Storyboard
            {
                RepeatBehavior = RepeatBehavior.Forever
            };

            Storyboard.SetTarget(animation, HighlightRect);
            Storyboard.SetTargetProperty(animation, new PropertyPath(FrameworkElement.WidthProperty));

            Storyboard.SetTarget(pause, HighlightRect);
            Storyboard.SetTargetProperty(pause, new PropertyPath(FrameworkElement.WidthProperty));

            storyboard.Children.Add(animation);
            storyboard.Children.Add(pause);

            storyboard.Begin();
        }


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            StartHighlightAnimation();
        }
    }
}
