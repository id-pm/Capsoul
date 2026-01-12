using Lingy.Models;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Lingy
{
    public class AppState : INotifyPropertyChanged
    {
        #region INotifyPropChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        #endregion

        #region Singleton
        private static readonly Lazy<AppState> _instance = new Lazy<AppState>(() => new AppState());
        public static AppState Instance => _instance.Value;
        #endregion

        private static Properties.Settings S => Properties.Settings.Default;
        private AppState() 
        {
            if (S.Buttons == null)
                S.Buttons = new StringCollection();
            if(S.Buttons.Count == 0)
            {
                S.Buttons.Add("Sample Snippet 1");
                S.Buttons.Add("Sample Snippet 2");
                S.Buttons.Add("Sample Snippet 3");
                S.Save();
            }
            foreach(string btnText in S.Buttons)
            {
                Buttons.Add(new SnippetButton { Text = btnText });
            }
            Buttons.CollectionChanged += OnCollectionChanged;
        }
        public void SaveSettings()
        {
            S.Save();
        }
        public double MinButtonSize { get; set; } = 60;
        public double MinButtonSizeWithBorder
        {
            get
            {
                return MinButtonSize + 10;
            }
        }
        public double BaseZoom { get; set; } = 1.2;
        #region Menu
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
        public double ZoomMenu
        {
            get => S.ZoomMenu;
            set { if (S.ZoomMenu != value) { S.ZoomMenu = value; OnPropertyChanged(nameof(ZoomMenu)); } }
        }
        #endregion

        #region SettingsPage
        public string Theme
        {
            get => S.Theme;
            set { if (S.Theme != value) { S.Theme = value; OnPropertyChanged(nameof(Theme)); } }
        }
        public string Lang
        {
            get => S.Lang;
            set { if (S.Lang != value) { S.Lang = value; OnPropertyChanged(nameof(Lang)); } }
        }
        public bool AutoStart
        {
            get => S.AutoStart;
            set
            {
                if (S.AutoStart != value)
                {
                    S.AutoStart = value;
                    S.Save();
                    OnPropertyChanged(nameof(AutoStart));
                    string AppName = "Lingy";
                    using RegistryKey key = Registry.CurrentUser.OpenSubKey(
                           @"Software\Microsoft\Windows\CurrentVersion\Run",
                           writable: true);
                    if (S.AutoStart)
                    {
                        string AutoStartArgument = "--silent";
                        string exePath = Environment.ProcessPath!;

                        key.SetValue(AppName, $"\"{exePath}\" {AutoStartArgument}");
                    }
                    else
                    {
                        key.DeleteValue(AppName, false);
                    }
                }
            }
        }
        private bool _isGameMode;
        public bool IsGameMode 
        { 
            get => _isGameMode;
            set {
                if (_isGameMode != value)
                { 
                    _isGameMode = value;
                    OnPropertyChanged(nameof(IsGameMode)); 
                }
            }
        }
        //public bool IsGameMode
        //{
        //    get => S.GameMode;
        //    set { if (S.GameMode != value) { S.GameMode = value; S.Save(); OnPropertyChanged(nameof(IsGameMode)); } }
        //}
        #endregion

        #region SnippetPanel
        public static ObservableCollection<SnippetButton> Buttons { get; set; } = [];
        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    for (int i = 0; i < e.NewItems!.Count; i++)
                    {
                        var item = (SnippetButton)e.NewItems[i]!;
                        int insertIndex = e.NewStartingIndex >= 0 ? e.NewStartingIndex + i : S.Buttons.Count;
                        S.Buttons.Insert(insertIndex, item.Text);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    foreach (SnippetButton item in e.OldItems!)
                        S.Buttons.Remove(item.Text);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    for (int i = 0; i < e.NewItems!.Count; i++)
                        S.Buttons[e.NewStartingIndex + i] = ((SnippetButton)e.NewItems[i])!.Text;
                    break;

                case NotifyCollectionChangedAction.Move:
                    var movedItem = S.Buttons[e.OldStartingIndex];
                    S.Buttons.RemoveAt(e.OldStartingIndex);
                    S.Buttons.Insert(e.NewStartingIndex, movedItem);
                    return;

                case NotifyCollectionChangedAction.Reset:
                    S.Buttons.Clear();
                    break;
            }
            SaveSettings();
        }
        public double ZoomSnippetPanel
        {
            get => S.ZoomSnippetPanel;
            set { if (S.ZoomSnippetPanel != value) { S.ZoomSnippetPanel = value; OnPropertyChanged(nameof(ZoomSnippetPanel)); } }
        }
        public WindowPositionMode SnippetDisplayMode
        {
            get => (WindowPositionMode)S.SnippetDisplayMode;
            set { if (S.SnippetDisplayMode != (ushort)value) { S.SnippetDisplayMode = (ushort)value; OnPropertyChanged(nameof(SnippetDisplayMode)); } }
        }
        public double WidthPanel
        {
            get => S.WidthPanel;
            set { if (S.WidthPanel != value) { S.WidthPanel = value; OnPropertyChanged(nameof(WidthPanel)); } }
        }
        public bool SnippetPanelState
        {
            get => S.SnippetPanelState;
            set { if (S.SnippetPanelState != value) { S.SnippetPanelState = value; S.Save(); OnPropertyChanged(nameof(SnippetPanelState)); } }
        }
        #endregion

        #region Translit
        public WindowPositionMode TranslitDisplayMode
        {
            get => (WindowPositionMode)S.TranslitDisplayMode;
            set { if (S.TranslitDisplayMode != (ushort)value) { S.TranslitDisplayMode = (ushort)value; OnPropertyChanged(nameof(TranslitDisplayMode)); } }
        }
        public double ZoomTranslit
        {
            get => S.ZoomTranslit;
            set { if (S.ZoomTranslit != value) { S.ZoomTranslit = value; OnPropertyChanged(nameof(ZoomTranslit)); } }
        }
        public bool ToggleLang
        {
            get => S.ToggleLang;
            set { if (S.ToggleLang != value) { S.ToggleLang = value; S.Save(); OnPropertyChanged(nameof(ToggleLang)); } }
        }
        public bool TranslitState
        {
            get => S.TranslitState;
            set { if (S.TranslitState != value) { S.TranslitState = value; S.Save(); OnPropertyChanged(nameof(TranslitState)); } }
        }
        #endregion

        #region Keyboard
        public ReadOnlyCollection<Key> SystemKeys = new([Key.Tab, Key.CapsLock, Key.LShift, Key.Alt, Key.LAlt, Key.RAlt, Key.Space]);
        public bool KeyboardBindState
        {
            get => S.KeyboardBindState;
            set { if (S.KeyboardBindState != value) { S.KeyboardBindState = value; S.Save(); OnPropertyChanged(nameof(KeyboardBindState)); } }
        }
        public bool AltMode
        {
            get => S.AltMode;
            set { if (S.AltMode != value) { S.AltMode = value; S.Save(); OnPropertyChanged(nameof(AltMode)); } }
        }
        public static BindDictionary Bindings { get; } = new BindDictionary("bd.json");
        #endregion
    }

}
