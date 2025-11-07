using System;
using System.ComponentModel;
using System.Windows;
using WPFLocalizeExtension.Engine;

namespace Lingy.Models
{
    public class MenuButton : INotifyPropertyChanged
    {
        public MenuButton()
        {
            LocalizeDictionary.Instance.PropertyChanged += Instance_PropertyChanged;
        }

        private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Text = _key;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private string _text;
        private string _key;
        public string Text
        {
            get { return _text; }
            set
            {
                _key = value;
                var l = LocalizeDictionary.Instance.GetLocalizedObject(value, Application.Current.MainWindow, LocalizeDictionary.Instance.Culture);
                _text = l == null ? value : l.ToString();
                OnPropertyChanged(nameof(Text));
            }
        }
        public Type PageType { get; set; }
        public string Icon { get; set; }
        public int Panel { get; set; }
        public bool IsActive { get; set; }
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
