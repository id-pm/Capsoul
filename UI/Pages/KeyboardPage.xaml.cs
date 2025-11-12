using Lingy.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for KeyboardPage.xaml
    /// </summary>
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
            string temp = bind.Text;
            bind.Text = bind.AltText;
            bind.AltText = temp;
            AppState.SaveBindingsCollection();
            MainBindTextBox.Text = bind.Text;
            AltBindTextBox.Text = bind.AltText;
        }

        private void Keyboard_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (!(e.PropertyName is nameof(Keyboard.SelectedKey))) return;
            MainBindTextBox.IsEnabled = false;
            AltBindTextBox.IsEnabled = false;
            CustomButton.Content = Keyboard.SelectedKey.Label;
            bind = AppState.Bindings.FirstOrDefault(x => x.KeyCode == (int)Keyboard.SelectedKey.Key);
            if(bind != null)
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
