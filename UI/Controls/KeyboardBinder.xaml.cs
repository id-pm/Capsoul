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
        public event PropertyChangedEventHandler PropertyChanged;
        public bool IsClicked { get; set; } = true;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        Key[] _duplicates = { Key.Enter, Key.Home, Key.Up, Key.PageUp, Key.Left, Key.Right, Key.End, Key.Down, Key.PageDown, Key.Insert, Key.Delete };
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
            //InitMainKeyboard();
            //InitNavigationKeyboard();
            //BuildDuplicateMap();
            //IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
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
            }
            _dictionaryKeys = layout.KeysByVirtualKey;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.System || !IsClicked) return;
            Key keyCode = (Key)KeyInterop.VirtualKeyFromKey(e.Key);
            if (keyCode == Key.NumLock) IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            if(_dictionaryKeys.TryGetValue(keyCode, out var list))
                SelectedKey = list.FirstOrDefault();
            //if(keys.Count() == 0)
            //{
            //    SelectedKey = new KeyModel() { Key = (Key)keyCode, Label = e.Key.ToString() };
            //}
            //foreach (var keyModel in keys)
            //{
            //    if (keyModel != null && keyModel.IsSystem == false)
            //    {
            //        SelectedKey = keyModel;
            //    }

            //}
        }
        private void FindKeysAndSetPressed(Key key, bool value)
        {
            foreach (var keyConfig in _dictionaryKeys[key])
            {
                keyConfig.IsPressed = value;
            }
        }

        private void BuildDuplicateMap()
        {
            //_duplicateMap = _duplicates.ToDictionary(
            //    k => k,
            //    k => MainKeyboardRows.SelectMany(r => r)
            //             .Concat(NavigationKeyboardRows.SelectMany(r => r))
            //             .Concat(NumPadKeyboardRows.SelectMany(r => r))
            //             .Where(x => x.Key == k)
            //             .ToList()
            //);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SelectedKey = ((Button)sender).DataContext as KeyConfig;
        }
        
    }
}
