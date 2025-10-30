using Lingy.UI.Controls;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Lingy
{
    public class AppState : INotifyPropertyChanged
    {
        private static readonly Lazy<AppState> _instance = new Lazy<AppState>(() => new AppState());
        private static Properties.Settings S => Properties.Settings.Default;

        private AppState() 
        {
            if (S.Buttons == null)
                S.Buttons = new StringCollection();
        }
        public bool IsMenuOpened
        {
            get => S.IsMenuOpened;
            set { if (S.IsMenuOpened != value) { S.IsMenuOpened = value; OnPropertyChanged(nameof(IsMenuOpened)); } }
        }
        private bool _isMenuPinned = true;
        public bool IsMenuPinned
        {
            get => _isMenuPinned;
            set { if (_isMenuPinned != value) { _isMenuPinned = value; OnPropertyChanged(nameof(IsMenuPinned)); } }
        }
        public static AppState Instance => _instance.Value;
        public double MinButtonSize { get; set; } = 60;
        public double MinButtonSizeWithBorder { get 
            {
                return MinButtonSize + 10;
            } }
        public double BaseZoom { get; set; } = 1.2;
        public double Zoom
        {
            get => S.Zoom;
            set { if (S.Zoom != value) { S.Zoom = value; OnPropertyChanged(nameof(Zoom)); } }
        }
        public double ZoomMenu
        {
            get => S.ZoomMenu;
            set { if (S.ZoomMenu != value) { S.ZoomMenu = value; OnPropertyChanged(nameof(ZoomMenu)); } }
        }
        public double WidthPanel
        {
            get => S.WidthPanel;
            set { if (S.WidthPanel != value) { S.WidthPanel = value; OnPropertyChanged(nameof(WidthPanel)); } }
        }

        public static ObservableCollection<SnippetButton> Buttons { get; set; } = [];

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void SaveSettings()
        {
            Properties.Settings.Default.Save();
        }
    }
}
