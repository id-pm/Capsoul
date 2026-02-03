using Capsoul.Models;
using Capsoul.UI.Controls;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Capsoul
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isOverlayMode = false;
        private const double OverlayThreshold = 700;
        private TutorialController _tutorial;
        public MainWindow()
        {
            InitializeComponent();
            SizeChanged += MainWindow_SizeChanged;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _tutorial = new TutorialController(Content as FrameworkElement);
            OpenPage(new UI.Pages.MainPage());
        }

        private void StartTutorial()
        {
            _tutorial.Start();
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
            MenuControl.MenuPinned(!_isOverlayMode);
            Grid.SetColumnSpan(MenuControl, _isOverlayMode ? 2 : 1);
        }

        public void OpenPage(Page page)
        {
            if (MainFrame.Content?.GetType() == page.GetType())
                return;

            MainFrame.Navigate(page);

            var attr = page.GetType().GetCustomAttribute<MenuPageAttribute>();
            TitlePage.SetResourceReference(TextBlock.TextProperty, attr.Title);

            if (page is ITutorialProvider provider)
            {
                var steps = provider.BuildTutorial();
                _tutorial.LoadSteps(steps);
            }

            if (attr?.StateProperty == null)
            {
                ServiceStateCheckBox.Visibility = Visibility.Collapsed;
                BindingOperations.ClearBinding(ServiceStateCheckBox, CheckBox.IsCheckedProperty);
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
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StartTutorial();

        }
    }
}