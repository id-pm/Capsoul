using Lingy.Models;
using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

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
        }
    }
}