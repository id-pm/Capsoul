using Capsoul.Interfaces;
using Capsoul.Models;
using Capsoul.Models.Keyboard;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Key = Capsoul.Models.Key;

namespace Capsoul.UI.Controls
{
    public partial class KeyboardBinder : UserControl, INotifyPropertyChanged
    {
        public KeyboardInitMode Mode
        {
            get => (KeyboardInitMode)GetValue(ModeProperty);
            set => SetValue(ModeProperty, value);
        }
        private KeyboardLayout _layout;
        private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not KeyboardBinder binder)
                return;

            if (binder._layout == null || binder.Mode == KeyboardInitMode.Default)
                return;
            binder.ApplyMode();
        }
        private Window _window;
        public KeyboardBinder()
        {
            InitializeComponent();
            _layout = Services.KeyboardLayoutService.Load("keyboard");
            DataContext = this;
            IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            Loaded += KeyboardBinder_Loaded;
            Unloaded += KeyboardBinder_Unloaded;
        }
        private void ApplyMode()
        {
            SetState(Mode, _layout);
        }
        public static readonly DependencyProperty ModeProperty =
        DependencyProperty.Register( nameof(Mode), typeof(KeyboardInitMode), typeof(KeyboardBinder),
            new PropertyMetadata(KeyboardInitMode.Default, OnModeChanged));

        private IKeyboardInitState _state;
        public ObservableCollection<KeyboardSection> Sections { get; } = [];
        internal Dictionary<Key, List<KeyConfig>> DictionaryKeys { get; set; } = [];
        internal Dictionary<string, List<KeyConfig>> DictionaryKeysByState { get; set; } = [];
        public bool IsClicked { get; set; } = true;

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        #endregion

        private bool _isNumLockOn;
        public bool IsNumLockOn
        {
            get => _isNumLockOn;
            set
            {
                _isNumLockOn = value;
                if (DictionaryKeysByState.TryGetValue("NumLock", out List<KeyConfig> numKeys))
                {
                    foreach (var key in numKeys)
                        key.ApplyState(_isNumLockOn ? "On" : "Off");
                }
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
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_state == null)
                return;

            _state.OnKeyDown(this, e);
        }
        private void KeyboardBinder_Loaded(object sender, RoutedEventArgs e)
        {
            _window = Window.GetWindow(this);
            if (_window != null)
            {
                _window.PreviewKeyDown += Window_PreviewKeyDown;
            }
        }

        private void KeyboardBinder_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_window != null)
            {
                _window.PreviewKeyDown -= Window_PreviewKeyDown;
                _window = null;
            }
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.System || !IsClicked) return;
            Key keyCode = (Key)KeyInterop.VirtualKeyFromKey(e.Key);
            if (AppState.Instance.SystemKeys.Contains(keyCode)) return;
            if (keyCode == Key.NumLock) IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            if (DictionaryKeys.TryGetValue(keyCode, out var list))
                SelectedKey = list.FirstOrDefault();
        }
        private void FindKeysAndSetPressed(Key key, bool value)
        {
            foreach (var keyConfig in DictionaryKeys[key])
            {
                if(keyConfig.Key == key)
                    keyConfig.IsPressed = value;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.DataContext is not KeyConfig config)
                return;

            _state.OnKeyClicked(this, config);
        }
        public void SetState(KeyboardInitMode mode, KeyboardLayout layout)
        {
            _state = KeyboardInitializer.SetMode(mode)();
            _state.InitKeyboard(this, layout);
        }
    }
}
