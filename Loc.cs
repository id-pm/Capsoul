using System;
using System.Linq;
using System.Windows;

namespace Lingy
{
    public static class Loc
    {
        public static string Get(string key)
        {
            return Application.Current.Resources[key] as string ?? $"[{key}]";
        }
        public static void SetLanguage(string lang)
        {
            var dict = new ResourceDictionary();
            try
            {
                dict.Source = new Uri($"Localization/Strings.{lang}.xaml", UriKind.Relative);
            }
            catch
            {
                dict.Source = new Uri($"Localization/Strings.en.xaml", UriKind.Relative);
            }

            var oldDict = Application.Current.Resources.MergedDictionaries
                       .FirstOrDefault(d => d.Source != null &&
                                            d.Source.OriginalString.Contains("Strings."));
            if (oldDict != null)
            {
                int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldDict);
                Application.Current.Resources.MergedDictionaries[index] = dict;
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(dict);
            }
        }
    }
}
