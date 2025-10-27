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
        private bool _isMenuOpen = false;
        private bool _isOverlayMode = false;
        private const double OverlayThreshold = 700;
        private double menuMinSize;
        public MainWindow()
        {
            InitializeComponent();
            menuMinSize = MenuColumn.Width.Value;
            MenuControl.ToggleMenuClicked += OnToggleMenuClicked;
            MenuControl.MenuOptionSelected += MenuOptionSelected;
            SizeChanged += MainWindow_SizeChanged;
        }

        private void MenuOptionSelected(object sender, string e)
        {
            try
            {
                string namespaceName = "Lingy.UI.Controls.MenuControls";

                // Формуємо повну назву типу
                string fullTypeName = $"{namespaceName}.{e}";

                // Пошук типу за назвою
                Type pageType = Type.GetType(fullTypeName);

                if (pageType == null)
                {
                    MessageBox.Show($"Не знайдено сторінку: {fullTypeName}");
                    return;
                }

                // Створюємо екземпляр UserControl
                var pageInstance = Activator.CreateInstance(pageType) as UserControl;

                if (pageInstance != null)
                {
                    MainContent.Content = pageInstance;
                }
                else
                {
                    MessageBox.Show($"Тип {fullTypeName} не є UserControl");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при завантаженні сторінки: {ex.Message}");
            }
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
            if (_isOverlayMode)
            {
                MenuControl.HorizontalAlignment = HorizontalAlignment.Left;
                MenuColumn.Width = new GridLength(0);
                Grid.SetColumnSpan(MenuControl, 2);
            }
            else
            {
                MenuControl.Width = Double.NaN;
                MenuControl.Height = Double.NaN;
                MenuControl.HorizontalAlignment = HorizontalAlignment.Stretch;
                MenuControl.VerticalAlignment = VerticalAlignment.Stretch;
                Grid.SetColumnSpan(MenuControl, 1);
            }
            SetMenuSize(!_isMenuOpen);
        }
        private void OnToggleMenuClicked(object sender, EventArgs e)
        {
            SetMenuSize(_isMenuOpen);
            _isMenuOpen = !_isMenuOpen;
        }
        private void SetMenuSize(bool state)
        {
            if (state)
            {
                if (_isOverlayMode)
                {
                    MenuControl.Width = menuMinSize;
                    MenuControl.Height = menuMinSize;
                    MenuControl.VerticalAlignment = VerticalAlignment.Top;
                }
                else
                {
                    MenuColumn.Width = new GridLength(menuMinSize);
                }
                
            }
            else
            {
                if (_isOverlayMode)
                {
                    MenuControl.Width = 200;
                    MenuControl.Height = Double.NaN;
                    MenuControl.VerticalAlignment = VerticalAlignment.Stretch;
                }
                else
                {
                    MenuColumn.Width = new GridLength(200);
                }
            }
        }
    }
}