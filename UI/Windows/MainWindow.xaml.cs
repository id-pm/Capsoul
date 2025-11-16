using System;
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
                _isOverlayMode = shouldOverlay;
                UpdateMenuMode();
            }
        }
        private void UpdateMenuMode()
        {
            MenuControl.IsMenuPinned(!_isOverlayMode);
            Grid.SetColumnSpan(MenuControl, _isOverlayMode ? 2 : 1);
        }
    }
}