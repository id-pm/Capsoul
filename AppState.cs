using Lingy.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Text.Json;

namespace Lingy
{
    public class AppState : INotifyPropertyChanged
    {
        private static readonly Lazy<AppState> _instance = new Lazy<AppState>(() => new AppState());
        private static Properties.Settings S => Properties.Settings.Default;
        public static ObservableCollection<KeyTextBinding> Bindings { get; } = new();
        private AppState() 
        {
            if (S.Buttons == null)
                S.Buttons = new StringCollection();
            if(S.Buttons.Count == 0)
            {
                S.Buttons.Add("Sample Snippet 1");
                S.Buttons.Add("Sample Snippet 2");
                S.Buttons.Add("Sample Snippet 5");
                S.Save();
            }
            foreach(string btnText in S.Buttons)
            {
                Buttons.Add(new SnippetButton { Text = btnText });
            }
            Buttons.CollectionChanged += OnCollectionChanged;
            LoadBindingsCollection();
            Bindings.CollectionChanged += (_, e) => SaveBindingsCollection();
        }
        #region BindingsCollection
        private const string FilePath = "keybindings.json";
        private void LoadBindingsCollection()
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<List<KeyTextBinding>>(json);
                if (loaded != null)
                {
                    Bindings.Clear();
                    foreach (var item in loaded)
                        Bindings.Add(item);
                }
            }
        }

        public static void SaveBindingsCollection()
        {
            var json = JsonSerializer.Serialize(Bindings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
        #endregion
        public bool IsMenuOpened
        {
            get => S.IsMenuOpened;
            set { if (S.IsMenuOpened != value) { S.IsMenuOpened = value; OnPropertyChanged(nameof(IsMenuOpened)); } }
        }
        public bool AltMode
        {
            get => S.AltMode;
            set { if (S.AltMode != value) { S.AltMode = value; S.Save(); OnPropertyChanged(nameof(AltMode)); } }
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
        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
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
                    foreach (var item in S.Buttons)
                        S.Buttons.Add(item);
                    break;
            }
            SaveSettings();
        }
        public void SaveSettings()
        {
            S.Save();
        }
    }
}
