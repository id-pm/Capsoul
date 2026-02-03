using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Capsoul.Services
{
    internal class LocalizationService : IAppService
    {
        #region IAppService

        private bool _isRunning;
        public bool IsRunning => _isRunning;
        public async Task StartAsync(CancellationToken token = default)
        {
            if (_isRunning) return;

            SetLanguage(AppState.Instance.Lang);

            _isRunning = true;
        }
        public async Task StopAsync(CancellationToken token = default)
        {
            if (!_isRunning) return;


            _isRunning = false;
        }


        #endregion


        public static event PropertyChangedEventHandler PropertyChanged;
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
                AppState.Instance.Lang = lang;
            }
            catch
            {
                dict.Source = new Uri($"Localization/Strings.en.xaml", UriKind.Relative);
                AppState.Instance.Lang = "en";
            }
            AppState.SaveSettings();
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
            PropertyChanged?.Invoke(new object(), new PropertyChangedEventArgs("Language"));
        }
    }
}
