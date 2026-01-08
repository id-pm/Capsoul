using Lingy.Models;
using Lingy.UI.Adorners;
using Lingy.UI.Controls;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;

namespace Lingy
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
            //MainFrame.Navigate(new UI.Pages.KeyboardPage());
            SizeChanged += MainWindow_SizeChanged;
        }
        private void StartTutorial()
        {
            _tutorial.Start();
            //var layer = AdornerLayer.GetAdornerLayer(this.Content as UIElement);

            //var tutorial = new OverlayAdorner(this.Content as FrameworkElement);

            //layer.Add(tutorial);

            //tutorial.Start(new List<TutorialStep>
            //{
            //    new TutorialStep
            //    {
            //        Target = MenuControl,
            //        Text = "Це основна кнопка запуску"
            //    },
            //    new TutorialStep
            //    {
            //        Target = MainGrid,
            //        Text = "Тут вводяться дані"
            //    }
            //});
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
            if (page is ITutorialProvider provider)
            {
                var steps = provider.BuildTutorial();
                _tutorial.LoadSteps(steps);
            }

            if (attr.StateProperty == null)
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
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StartTutorial();

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _tutorial = new TutorialController(Content as FrameworkElement);
        }
    }
}