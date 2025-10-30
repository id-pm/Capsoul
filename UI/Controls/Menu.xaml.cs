using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Lingy.UI.Controls
{
    /// <summary>
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class MenuControl : UserControl
    {
        public event EventHandler ToggleMenuClicked;
        public event EventHandler<string> MenuOptionSelected;
        private Button _activeButton;

        public MenuControl()
        {
            InitializeComponent();
            var buttons = MenuLoader.LoadMenu();
            foreach (var btn in buttons)
            {
                var button = new Button
                {
                    Content = btn,
                };
                (MenuOptions.Children[btn.Panel] as StackPanel).Children.Add(button);
            }
            MenuButton.Content = new { Icon = "Menu" };
        }

        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            //if (Application.Current.Resources.MergedDictionaries[0].Source.OriginalString.Contains("Dark"))
            //    ThemeManager.ApplyTheme("Light");
            //else
            //    ThemeManager.ApplyTheme("Dark");
            ToggleMenuClicked?.Invoke(this, EventArgs.Empty);
            //AppState.Instance.IsMenuPinned = !AppState.Instance.IsMenuPinned;
            AppState.Instance.IsMenuOpened = !AppState.Instance.IsMenuOpened;
        }
        private void SelectMenuOption(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Content is MenuButton mb)
            {
                var control = (UserControl)Activator.CreateInstance(mb.PageType);
                ((MainWindow)Application.Current.MainWindow).MainContent.Content = control;
                if(_activeButton != null)
                    _activeButton.Tag = null;
                _activeButton = btn;
                _activeButton.Tag = "Active";
            }
        }
        public void IsMenuPinned(bool isPinned)
        {
            AppState.Instance.IsMenuPinned = isPinned;
        }
    }

    public static class MenuLoader
    {
        public static ObservableCollection<MenuButton> LoadMenu()
        {
            var menuItems = new ObservableCollection<MenuButton>();

            var assembly = Assembly.GetExecutingAssembly();

            var controls = assembly.GetTypes()
                .Select(t => new { Type = t, Attr = t.GetCustomAttribute<MenuPageAttribute>() })
                .Where(x => x.Type.IsSubclassOf(typeof(UserControl)) && x.Attr != null)
                .OrderBy(x => x.Attr.Order);

            foreach (var x in controls)
            {
                var attr = x.Attr;

                menuItems.Add(new MenuButton
                {
                    Text = attr.Title,
                    PageType = x.Type,
                    Icon = attr.Icon,
                    Panel = attr.Panel
                });
            }

            return menuItems;
        }
    }

    public class MenuButton
    {
        public string Text { get; set; }
        public Type PageType { get; set; }
        public string Icon { get; set; }
        public int Panel { get; set; }
        public bool IsActive { get; set; }
    }
}
