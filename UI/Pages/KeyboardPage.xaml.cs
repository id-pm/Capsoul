using System.Windows.Controls;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for KeyboardPage.xaml
    /// </summary>
    public partial class KeyboardPage : Page
    {
        public KeyboardPage()
        {
            InitializeComponent();
            Keyboard.PropertyChanged += Keyboard_PropertyChanged;
        }

        private void Keyboard_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
           if(e.PropertyName is nameof(Keyboard.SelectedKey))
           {
                CustomButton.Content = Keyboard.SelectedKey.Label;
           }
        }
    }
}
