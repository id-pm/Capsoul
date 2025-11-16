using Lingy.Models;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for KeyboardPage.xaml
    /// </summary>
    /// 
    [MenuPage("KeyboardPage", "Settings")]
    public partial class KeyboardPage : Page
    {
        private double width = 40;
        private KeyTextBinding bind;
        public KeyboardPage()
        {
            InitializeComponent();
            Keyboard.PropertyChanged += Keyboard_PropertyChanged;
            label.IsVisibleChanged += (_, _) =>
                MyRow.Height = new GridLength(label.IsVisible ? width : 0);
            label.MouseDown += SwapBindText;
            MyRow.Height = new GridLength(label.IsVisible ? width : 0);
            
        }

        private void SwapBindText(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (bind == null) return;
            AppState.Bindings.Swap(bind.KeyCode, out bind);
            MainBindTextBox.Text = bind.Text;
            AltBindTextBox.Text = bind.AltText;
        }

        private void Keyboard_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (!(e.PropertyName is nameof(Keyboard.SelectedKey))) return;
            MainBindTextBox.IsEnabled = false;
            AltBindTextBox.IsEnabled = false;
            CustomButton.Content = Keyboard.SelectedKey.Label;
            if(AppState.Bindings.TryGetValue((int)Keyboard.SelectedKey.Key, out bind))
            {
                MainBindTextBox.Text = bind.Text;
                AltBindTextBox.Text = bind.AltText;
            }
            else
            {
                MainBindTextBox.Text = "";
                AltBindTextBox.Text = "";
            }
            
        }
    }
}
