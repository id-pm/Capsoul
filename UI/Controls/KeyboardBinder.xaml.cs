using Lingy.Models;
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
        public ObservableCollection<ObservableCollection<KeyModel>> Main { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> Second { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> NumRows { get; } = [];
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
                InitKeyboard();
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
                if (_isNumLockOn)
                    InitKeyboard3();
                else
                    InitKeyboardNum();
                OnPropertyChanged(nameof(IsNumLockOn));
            }
        }
        private KeyModel _selectedKey;
        public KeyModel SelectedKey
        {
            get => _selectedKey;
            set
            {
                if(_selectedKey ==  value) return;
                if (_selectedKey != null)
                {
                    FindKeysAndSetPressed(_selectedKey, false);
                }
                _selectedKey = value;
                FindKeysAndSetPressed(_selectedKey, true);
                OnPropertyChanged(nameof(SelectedKey));
            }
        }
        public KeyboardBinder()
        {
            InitializeComponent();
            DataContext = this;
            bool isNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            InitKeyboard();
            InitKeyboard2();
            IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            Loaded += (s, e) =>
            {
                Window window = Window.GetWindow(this);
                if (window != null)
                {
                    window.PreviewKeyDown += Window_KeyDown;
                    //window.PreviewKeyUp += Window_KeyUp;
                }
            };
        }

        private void InitKeyboard()
        {
            Main.Clear();

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Esc", Key = Key.Escape},
                new KeyModel { Label = "F1", Key = Key.F1 , GapBefore = 44},
                new KeyModel { Label = "F2", Key = Key.F2 },
                new KeyModel { Label = "F3", Key = Key.F3 },
                new KeyModel { Label = "F4", Key = Key.F4 },
                new KeyModel { Label = "F5", Key = Key.F5 , GapBefore = 24},
                new KeyModel { Label = "F6", Key = Key.F6 },
                new KeyModel { Label = "F7", Key = Key.F7 },
                new KeyModel { Label = "F8", Key = Key.F8},
                new KeyModel { Label = "F9", Key = Key.F9 , GapBefore = 24},
                new KeyModel { Label = "F10", Key = Key.F10 },
                new KeyModel { Label = "F11", Key = Key.F11 },
                new KeyModel { Label = "F12", Key = Key.F12 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "`", Key = Key.Oem3 },
                new KeyModel { Label = "1", Key = Key.D1 },
                new KeyModel { Label = "2", Key = Key.D2 },
                new KeyModel { Label = "3", Key = Key.D3 },
                new KeyModel { Label = "4", Key = Key.D4 },
                new KeyModel { Label = "5", Key = Key.D5 },
                new KeyModel { Label = "6", Key = Key.D6 },
                new KeyModel { Label = "7", Key = Key.D7 },
                new KeyModel { Label = "8", Key = Key.D8 },
                new KeyModel { Label = "9", Key = Key.D9 },
                new KeyModel { Label = "0", Key = Key.D0 },
                new KeyModel { Label = "-", Key = Key.OemMinus },
                new KeyModel { Label = "=", Key = Key.OemPlus },
                new KeyModel { Label = "Backspace", Key = Key.Back, Width = 88 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Tab", Key = Key.Tab, Width = 60, IsSystem = true },
                new KeyModel { Label = "Q", Key = Key.Q },
                new KeyModel { Label = "W", Key = Key.W },
                new KeyModel { Label = "E", Key = Key.E },
                new KeyModel { Label = "R", Key = Key.R },
                new KeyModel { Label = "T", Key = Key.T },
                new KeyModel { Label = "Y", Key = Key.Y },
                new KeyModel { Label = "U", Key = Key.U },
                new KeyModel { Label = "I", Key = Key.I },
                new KeyModel { Label = "O", Key = Key.O },
                new KeyModel { Label = "P", Key = Key.P },
                new KeyModel { Label = "[", Key = Key.OemOpenBrackets },
                new KeyModel { Label = "]", Key = Key.Oem6 },
                new KeyModel { Label = "\\", Key = Key.Oem102 },
                new KeyModel { Label = "/", Key = Key.Oem5,Width=24},
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Caps Lock", Key = Key.CapsLock, Width = 72, IsSystem = true},
                new KeyModel { Label = "A", Key = Key.A },
                new KeyModel { Label = "S", Key = Key.S },
                new KeyModel { Label = "D", Key = Key.D },
                new KeyModel { Label = "F", Key = Key.F },
                new KeyModel { Label = "G", Key = Key.G },
                new KeyModel { Label = "H", Key = Key.H },
                new KeyModel { Label = "J", Key = Key.J },
                new KeyModel { Label = "K", Key = Key.K },
                new KeyModel { Label = "L", Key = Key.L },
                new KeyModel { Label = ";", Key = Key.Oem1 },
                new KeyModel { Label = "'", Key = Key.OemQuotes },
                new KeyModel { Label = "Enter", Key = Key.Return, Width = 100 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Shift", Key = Key.LShift, Width = 96, IsSystem = true},
                new KeyModel { Label = "Z", Key = Key.Z },
                new KeyModel { Label = "X", Key = Key.X },
                new KeyModel { Label = "C", Key = Key.C },
                new KeyModel { Label = "V", Key = Key.V },
                new KeyModel { Label = "B", Key = Key.B },
                new KeyModel { Label = "N", Key = Key.N },
                new KeyModel { Label = "M", Key = Key.M },
                new KeyModel { Label = ",", Key = Key.OemComma },
                new KeyModel { Label = ".", Key = Key.OemPeriod },
                new KeyModel { Label = "/", Key = Key.Oem2 },
                new KeyModel { Label = "Shift", Key = Key.RShift, Width = 120 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Ctrl", Key = Key.LControl, Width = 60 },
                new KeyModel { Label = "Win", Key = Key.LWin },
                new KeyModel { Label = "Alt", Key = Key.LAlt, Width = 60, IsSystem = true},
                new KeyModel { Label = "Space", Key = Key.Space, Width = 252, IsSystem = true },
                new KeyModel { Label = "Alt", Key = Key.RAlt, Width = 60, IsSystem = true },
                new KeyModel { Label = "Win", Key = Key.RWin },
                new KeyModel { Label = "Menu", Key = Key.Apps, Width = 60 },
                new KeyModel { Label = "Ctrl", Key = Key.RControl, Width = 60 },
            });
            foreach(var bind in AppState.Bindings)
            {
                foreach (var item in Main)
                {
                    var r = item.FirstOrDefault(x => (int)x.Key == bind.KeyCode);
                    if(r != null)
                        r.IsAssigned = true;
                }
            }
        }

        private void InitKeyboard2()
        {
            Second.Clear();

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Print Screen", Key = Key.PrintScreen },
                new KeyModel { Label = "Scroll Lock", Key = Key.Scroll },
                new KeyModel { Label = "Pause", Key = Key.Pause },
            });

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Insert", Key = Key.Insert },
                new KeyModel { Label = "Home", Key = Key.Home },
                new KeyModel { Label = "Page Up", Key = Key.PageUp },
            });

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Delete", Key = Key.Delete },
                new KeyModel { Label = "End", Key = Key.End },
                new KeyModel { Label = "Page Down", Key = Key.PageDown },
            });
            
                        // Порожній рядок — відступ між блоком навігації і стрілками
            Second.Add(new ObservableCollection<KeyModel>());
            
            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "↑", Key = Key.Up },
            });

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "←", Key = Key.Left },
                new KeyModel { Label = "↓", Key = Key.Down },
                new KeyModel { Label = "→", Key = Key.Right },
            });
            foreach (var bind in AppState.Bindings)
            {
                foreach (var item in Second)
                {
                    var r = item.FirstOrDefault(x => (int)x.Key == bind.KeyCode);
                    if (r != null)
                        r.IsAssigned = true;
                }
            }
        }
        private void InitKeyboard3()
        {
            NumRows.Clear();
            NumRows.Add(new());
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Num",Key=Key.NumLock},
                new KeyModel{Label="/",Key=Key.Divide},
                new KeyModel{Label="*",Key=Key.Multiply},
                new KeyModel{Label="-",Key=Key.Subtract},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="7",Key=Key.NumPad7},
                new KeyModel{Label="8",Key=Key.NumPad8},
                new KeyModel{Label="9",Key=Key.NumPad9},
                new KeyModel{Label="+",Key=Key.None},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="4",Key=Key.NumPad4},
                new KeyModel{Label="5",Key=Key.NumPad5},
                new KeyModel{Label="6",Key=Key.NumPad6},
                new KeyModel{Label="+",Key=Key.Add, IsTall= true},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="1",Key=Key.NumPad1},
                new KeyModel{Label="2",Key=Key.NumPad2},
                new KeyModel{Label="3",Key=Key.NumPad3},
                new KeyModel{Label="Enter", Key=Key.Enter},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="0",Key=Key.NumPad0,Width=84},
                new KeyModel{Label=".",Key=Key.Decimal},
                new KeyModel{Label="Enter",Key=Key.Enter, IsTall = true},
            });
            foreach (var bind in AppState.Bindings)
            {
                foreach (var item in NumRows)
                {
                    var r = item.FirstOrDefault(x => (int)x.Key == bind.KeyCode);
                    if (r != null)
                        r.IsAssigned = true;
                }
            }
        }
        private void InitKeyboardNum()
        {
            NumRows.Clear();
            NumRows.Add(new());
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Num", Key=Key.NumLock},
                new KeyModel{Label="/", Key=Key.Divide},
                new KeyModel{Label="*", Key=Key.Multiply},
                new KeyModel{Label="-", Key=Key.Subtract},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Home", Key = Key.Home},
                new KeyModel { Label = "↑", Key = Key.Up },
                new KeyModel { Label = "Page Up", Key = Key.PageUp },
                new KeyModel{Label="+", Key=Key.None},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel { Label = "←", Key = Key.Left },
                new KeyModel{Label="Clear", Key=Key.Clear},
                new KeyModel { Label = "→", Key = Key.Right },
                new KeyModel{Label="+", Key=Key.Add, IsTall= true},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel { Label = "End", Key = Key.End },
                new KeyModel { Label = "↓", Key = Key.Down },
                new KeyModel { Label = "Page Down", Key = Key.PageDown },
                new KeyModel{Label="Enter", Key=Key.Enter},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel { Label = "Insert", Key = Key.Insert, Width=84},
                new KeyModel { Label = "Delete", Key = Key.Delete },
                new KeyModel{Label="Enter", Key=Key.Enter, IsTall = true},
            });
            foreach (var bind in AppState.Bindings)
            {
                foreach (var item in NumRows)
                {
                    var r = item.FirstOrDefault(x => (int)x.Key == bind.KeyCode);
                    if (r != null)
                        r.IsAssigned = true;
                }
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.System || !IsClicked) return;
            int keyCode = KeyInterop.VirtualKeyFromKey(e.Key);
            if ((Key)keyCode == Key.NumLock) IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            var keys = FindKeysOnKeyboard((Key)keyCode);
            if(keys.Count() == 0)
            {
                SelectedKey = new KeyModel() { Key = (Key)keyCode, Label = e.Key.ToString() };
            }
            foreach (var keyModel in keys)
            {
                if (keyModel != null && keyModel.IsSystem == false)
                {
                    SelectedKey = keyModel;
                }

            }
        }
        private void FindKeysAndSetPressed(KeyModel keyModel, bool value)
        {
            if (_duplicates.Contains(keyModel.Key))
            {
                var keys = Main.SelectMany(row => row)
                      .Concat(Second.SelectMany(row => row))
                      .Concat(NumRows.SelectMany(row => row))
                      .Where(k => k.Key == keyModel.Key);
                foreach (var key in keys)
                    key.IsPressed = value;
            }
            else
            {
                keyModel.IsPressed = value;
            }
           
        }
        public IEnumerable<KeyModel> FindKeysOnKeyboard(Key key)
        {
            return Main.SelectMany(row => row)
                       .Concat(Second.SelectMany(row => row))
                       .Concat(NumRows.SelectMany(row => row))
                       .Where(k => k.Key == key);
        }
    }
}
