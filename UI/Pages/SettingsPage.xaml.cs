using Lingy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lingy.UI.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>

    [MenuPage("Settings", Panel = 1)]
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            //if (Application.Current.Resources.MergedDictionaries[0].Source.OriginalString.Contains("Dark"))
            //    ThemeManager.ApplyTheme("Light");
            //else
            //    ThemeManager.ApplyTheme("Dark");
        }
    }
}
