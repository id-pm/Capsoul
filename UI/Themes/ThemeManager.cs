using System;
using System.Windows;

namespace Lingy
{
    public static class ThemeManager
    {
        const string Path = "/UI/Themes/";
        public static void ApplyTheme(string theme)
        {
            string uri = theme switch
            {
                "Light" => $"{Path}LightTheme.xaml",
                _ => $"{Path}DarkTheme.xaml"
            };

            var dict = new ResourceDictionary { Source = new Uri(uri, UriKind.Relative) };

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }
}
