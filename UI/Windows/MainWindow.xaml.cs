using Lingy.Models;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Lingy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isOverlayMode = false;
        private const double OverlayThreshold = 700;
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new UI.Pages.KeyboardPage());
            SizeChanged += MainWindow_SizeChanged;
        }

        private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            bool shouldOverlay = e.NewSize.Width < OverlayThreshold;

            if (shouldOverlay != _isOverlayMode)
            {
                int marginTop = shouldOverlay ? 40 : 0; 
                MainFrame.Margin = new Thickness(0, marginTop, 0, 0);
                _isOverlayMode = shouldOverlay;
                UpdateMenuMode();
            }
        }
        private void UpdateMenuMode()
        {
            MenuControl.IsMenuPinned(!_isOverlayMode);
            Grid.SetColumnSpan(MenuControl, _isOverlayMode ? 2 : 1);
        }

        public void OpenPage(Page page)
        {
            MainFrame.Navigate(page);
            var attr = page.GetType().GetCustomAttribute<MenuPageAttribute>();
            TitlePage.SetResourceReference(TextBlock.TextProperty, attr.Title);
            if(attr.StateProperty == null)
            {
                ServiceStateCheckBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                ServiceStateCheckBox.Visibility = Visibility.Visible;

                var binding = new Binding
                {
                    Source = AppState.Instance,
                    Path = new PropertyPath(attr.StateProperty),
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };

                ServiceStateCheckBox.SetBinding(CheckBox.IsCheckedProperty, binding);

            }
        }
    }
}