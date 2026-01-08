using Lingy.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for KeyboardPage.xaml
    /// </summary>
    /// 
    [MenuPage("KeyboardPage", "Keyboard", nameof(AppState.Instance.KeyboardBindState))]
    public partial class KeyboardPage : Page, INotifyPropertyChanged, ITutorialProvider
    {
        private double width = 40;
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
            label.IsVisibleChanged += (_, _) =>
                MyRow.Height = new GridLength(label.IsVisible ? width : 0);
            label.MouseDown += SwapBindText;
            MyRow.Height = new GridLength(label.IsVisible ? width : 0);
            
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
                if (!AppState.Bindings.ContainsKey(bind.KeyCode))
                    return;
                AppState.Bindings.Swap(bind.KeyCode, out bind);
                MainBindTextBox.Text = bind.Text;
                AltBindTextBox.Text = bind.AltText;
                return;
            }
            (AltBindTextBox.Text, MainBindTextBox.Text) = (MainBindTextBox.Text, AltBindTextBox.Text);
        }

        private void Keyboard_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (!(e.PropertyName is nameof(Keyboard.SelectedKey))) return;
            EditPanel.Tag = false;
            CustomButton.Content = Keyboard.SelectedKey.Label;
            ExtraFlag = AppState.Bindings.TryGetValue((int)Keyboard.SelectedKey.Key, out bind);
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
            AppState.Bindings.Remove(bind.KeyCode);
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
                bind = AppState.Bindings.Add(bind.KeyCode, new(MainBindTextBox.Text, AltBindTextBox.Text));
                Keyboard.SelectedKey.IsAssigned = true;
                ExtraFlag = true;

            }
            EditPanel.Tag = false;
            Keyboard.IsClicked = true;
        }

        public IReadOnlyList<TutorialStep> BuildTutorial()
        {
            return new List<TutorialStep>
            {
                new() 
                {
                    Target = ShowPanelCheckBox,
                    Text = "nu tipa checkbox"
                },
                new()
                {
                    Target = MainBindTextBox,
                    Text = "takaya huynya"
                }
            };
        }
    }
}
