using System;
using System.Linq;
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
            
            var oldDict = Application.Current.Resources.MergedDictionaries
                       .FirstOrDefault(d => d.Source != null &&
                                            d.Source.OriginalString.Contains("Theme."));

            if (oldDict != null)
            {
                int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldDict);
                Application.Current.Resources.MergedDictionaries[index] = dict;
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(dict);
            }

            AppState.Instance.Theme = theme;
            AppState.Instance.SaveSettings();
        }
    }
}
