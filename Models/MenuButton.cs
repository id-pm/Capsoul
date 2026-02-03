using System;
using System.ComponentModel;
using Loc = Capsoul.Services.LocalizationService;

namespace Capsoul.Models
{
    public class MenuButton : INotifyPropertyChanged
    {
        public MenuButton()
        {
            Loc.PropertyChanged += Loc_PropertyChanged;
        }

        private void Loc_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            Text = _key;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private string _key;
        private string _text;
        public string Text
        {
            get { return _text; }
            set
            {
                _key = value;
                _text = Loc.Get(value);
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
