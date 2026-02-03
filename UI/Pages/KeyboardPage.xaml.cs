using Capsoul.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using BD = Capsoul.Services.BindDictionaryService;

namespace Capsoul.UI.Pages
{
    /// <summary>
    /// Interaction logic for KeyboardPage.xaml
    /// </summary>
    /// 
    [MenuPage("KeyboardPage", "Keyboard", nameof(AppState.Instance.KeyboardBindState))]
    public partial class KeyboardPage : Page, INotifyPropertyChanged, ITutorialProvider
    {
        private readonly double _width = 40;
        private KeyTextBinding bind;
        private bool _extraFlag;
        public bool ExtraFlag
        {
            get => _extraFlag;
            set
            {
                if (_extraFlag != value)
                {
                    _extraFlag = value;
                    OnPropertyChanged(nameof(ExtraFlag));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public KeyboardPage()
        {
            InitializeComponent();
            EditPanel.Tag = false;
            //EditAltText.Click += EditAltText_Click;
            Keyboard.PropertyChanged += Keyboard_PropertyChanged;
            AltTextBox.IsVisibleChanged += (_, _) =>
                MyRow.Height = new GridLength(AltTextBox.IsVisible ? _width : 0);
            AltTextBox.MouseDown += SwapBindText;
            MyRow.Height = new GridLength(AltTextBox.IsVisible ? _width : 0);
            
        }

        private void EditText_Click(object sender, RoutedEventArgs e)
        {
            if (bind == null) return;
            EditPanel.Tag = true;
            Keyboard.IsClicked = false;
        }

        private void SwapBindText(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if ((bool)EditPanel.Tag == false)
            {
                if (!BD.Instance.ContainsKey(bind.KeyCode))
                    return;
                BD.Instance.Swap(bind.KeyCode, out bind);
                MainBindTextBox.Text = bind.Text;
                AltBindTextBox.Text = bind.AltText;
                return;
            }
            (AltBindTextBox.Text, MainBindTextBox.Text) = (MainBindTextBox.Text, AltBindTextBox.Text);
        }

        private void Keyboard_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is not nameof(Keyboard.SelectedKey)) return;
            EditPanel.Tag = false;
            CustomButton.Content = Keyboard.SelectedKey.Label;
            ExtraFlag = BD.Instance.TryGetValue((int)Keyboard.SelectedKey.Key, out bind);
            if (!ExtraFlag)
            {
                bind = new((int)Keyboard.SelectedKey.Key, "", "");
            }
            MainBindTextBox.Text = bind.Text;
            AltBindTextBox.Text = bind.AltText;
        }

        private void EditTextCancel_Click(object sender, RoutedEventArgs e)
        {
            EditPanel.Tag = false;
            Keyboard.IsClicked = true;
            MainBindTextBox.Text = bind.Text;
            AltBindTextBox.Text = bind.AltText;
        }

        private void RemoveBindButton_Click(object sender, RoutedEventArgs e)
        {
            BD.Instance.Remove(bind.KeyCode);
            EditPanel.Tag = false;
            Keyboard.SelectedKey.IsAssigned = false;
            Keyboard.IsClicked = true;
            ExtraFlag = false;
            bind.Text = bind.AltText = MainBindTextBox.Text = AltBindTextBox.Text = "";
        }

        private void AddBindButton_Click(object sender, RoutedEventArgs e)
        {
            if(MainBindTextBox.Text.Length != 0 || AltBindTextBox.Text.Length != 0)
            {
                bind = BD.Instance.Add(bind.KeyCode, new(MainBindTextBox.Text, AltBindTextBox.Text));
                Keyboard.SelectedKey.IsAssigned = true;
                ExtraFlag = true;

            }
            EditPanel.Tag = false;
            Keyboard.IsClicked = true;
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return new Tutorial.TutorialBuilder("KeyboardPage")
                .Step()
                .Step()
                .Step([Caps, CustomButton])
                .Step(Keyboard)
                .Step(Keyboard, () => Keyboard.SelectedKey != null)
                .Step([Caps, CustomButton, MainBindTextBox])
                .Step([MainBindTextBox, EditPanel])
                .Step([ShowPanelCheckBox], () => ShowPanelCheckBox.IsChecked == true)
                .Step([AltGrid])
                .Step([AltTextBox])
                .Step(Keyboard)
                .Step([Legend])
                .Build();
        }
    }
}
