using Lingy.Models;
using Lingy.Models.Keyboard;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Key = Lingy.Models.Key;


namespace Lingy.UI.Controls
{
    public partial class KeyboardBinder : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<KeyboardSection> Sections { get; } = [];
        private Dictionary<Key, List<KeyConfig>> _dictionaryKeys = [];
        private Dictionary<string,List<KeyConfig>> _dictionaryKeysByState = [];
        public event PropertyChangedEventHandler PropertyChanged;
        public bool IsClicked { get; set; } = true;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        
        public KeyboardLayoutMode LayoutMode
        {
            get => _layoutMode;
            set
            {
                _layoutMode = value;
            }
        }
        private KeyboardLayoutMode _layoutMode = KeyboardLayoutMode.Compact;
        private bool _isNumLockOn;
        public bool IsNumLockOn
        {
            get => _isNumLockOn;
            set
            {
                _isNumLockOn = value;
                foreach (var key in _dictionaryKeysByState["NumLock"])
                    key.ApplyState(_isNumLockOn ? "On" : "Off");
                OnPropertyChanged(nameof(IsNumLockOn));
            }
        }
        private KeyConfig _selectedKey;
        public KeyConfig SelectedKey
        {
            get => _selectedKey;
            set
            {
                if(_selectedKey ==  value) return;
                if (_selectedKey != null)
                {
                    FindKeysAndSetPressed(_selectedKey.Key, false);
                }
                _selectedKey = value;
                FindKeysAndSetPressed(_selectedKey.Key, true);
                OnPropertyChanged(nameof(SelectedKey));
            }
        }
        public KeyboardBinder()
        {
            InitializeComponent();
            var layout = KeyboardLayoutLoader.Load(@"C:\Users\nekit\OneDrive\Desktop\keyboard.txt");
            DataContext = this;
            InitKeyboard(layout, "Default");
            //bool isNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            Loaded += (s, e) =>
            {
                Window window = Window.GetWindow(this);
                if (window != null)
                {
                    window.PreviewKeyDown += Window_KeyDown;
                }
            };
        }
        private void InitKeyboard(KeyboardLayout layout, string currentState)
        {
            Sections.Clear();
            foreach (var section in layout.Sections)
            {
                Sections.Add(section);
                foreach (var row in section.Rows)
                    foreach (var key in row.Keys)
                    {
                        if (string.IsNullOrEmpty(key.Group)) continue;
                        if (!_dictionaryKeysByState.TryGetValue(key.Group, out var list))
                        {
                            list = [];
                            _dictionaryKeysByState[key.Group] = list;
                        }

                        if (!list.Contains(key))
                            list.Add(key);
                    }
            }
            _dictionaryKeys = layout.KeysByVirtualKey;
            foreach(var systemKey in AppState.Instance.SystemKeys)
            {
                if(_dictionaryKeys.TryGetValue(systemKey, out var list))
                {
                    foreach (var key in list)
                    {
                        key.IsSystem = true;
                    }
                }
            }
            foreach(KeyTextBinding bind in AppState.Bindings)
            {
                if(_dictionaryKeys.TryGetValue((Key)bind.KeyCode, out var list))
                {
                    foreach (var key in list)
                    {
                        key.IsAssigned = true;
                    }
                }
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.System || !IsClicked) return;
            Key keyCode = (Key)KeyInterop.VirtualKeyFromKey(e.Key);
            if (AppState.Instance.SystemKeys.Contains(keyCode)) return;
            if (keyCode == Key.NumLock) IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            if(_dictionaryKeys.TryGetValue(keyCode, out var list))
                SelectedKey = list.FirstOrDefault();
        }
        private void FindKeysAndSetPressed(Key key, bool value)
        {
            foreach (var keyConfig in _dictionaryKeys[key])
            {
                if(keyConfig.Key == key)
                    keyConfig.IsPressed = value;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            KeyConfig config = ((Button)sender).DataContext as KeyConfig;
            if(AppState.Instance.SystemKeys.Contains(config.Key)) return;
            SelectedKey = config;
        }
        
    }
}
