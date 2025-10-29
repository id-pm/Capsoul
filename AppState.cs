using Lingy.UI.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Lingy
{
    public class AppState : INotifyPropertyChanged
    {
        private static readonly Lazy<AppState> _instance = new Lazy<AppState>(() => new AppState());
        private static Properties.Settings S => Properties.Settings.Default;

        private AppState() 
        {
            
        }
        public static AppState Instance => _instance.Value;
        public double MinButtonSize { get; set; } = 60;
        public double BaseZoom { get; set; } = 1.2;
        public double Zoom
        {
            get => S.Zoom;
            set { if (S.Zoom != value) { S.Zoom = value; OnPropertyChanged(nameof(Zoom)); } }
        }
        public double WidthPanel
        {
            get => S.WidthPanel;
            set { if (S.WidthPanel != value) { S.WidthPanel = value; OnPropertyChanged(nameof(WidthPanel)); } }
        }

        public static ObservableCollection<MenuButton> Buttons { get; } = [];

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void SaveSettings()
        {
            Properties.Settings.Default.Save();
        }
    }
}
