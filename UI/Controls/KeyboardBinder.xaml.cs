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
        private Dictionary<Key, List<KeyModel>> _duplicateMap;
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
                InitNumPad(_isNumLockOn);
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
                K("Esc", Key.Escape),
                K("F1", Key.F1, gapBefore: 44),
                K("F2", Key.F2),
                K("F3", Key.F3),
                K("F4", Key.F4),
                K("F5", Key.F5, gapBefore: 24),
                K("F6", Key.F6),
                K("F7", Key.F7),
                K("F8", Key.F8),
                K("F9", Key.F9,gapBefore: 24),
                K("F10", Key.F10),
                K("F11", Key.F11),
                K("F12", Key.F12),
            });
            Main.Add(new ObservableCollection<KeyModel>
            {
                K("`", Key.Oem3),
                K("1", Key.D1),
                K("2", Key.D2),
                K("3", Key.D3),
                K("4", Key.D4),
                K("5", Key.D5),
                K("6", Key.D6),
                K("7", Key.D7),
                K("8", Key.D8),
                K("9", Key.D9),
                K("0", Key.D0),
                K("-", Key.OemMinus),
                K("=", Key.OemPlus),
                K("Backspace", Key.Back, 88)
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                K("Tab", Key.Tab, 60, true),
                K("Q", Key.Q),
                K("W", Key.W),
                K("E", Key.E),
                K("R", Key.R),
                K("T", Key.T),
                K("Y", Key.Y),
                K("U", Key.U),
                K("I", Key.I),
                K("O", Key.O),
                K("P", Key.P),
                K("[", Key.OemOpenBrackets),
                K("]", Key.Oem6),
                K("\\", Key.Oem102),
                K("/", Key.Oem5, 24)
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                K("Caps Lock", Key.CapsLock, 72, true),
                K("A", Key.A),
                K("S", Key.S),
                K("D", Key.D),
                K("F", Key.F),
                K("G", Key.G),
                K("H", Key.H),
                K("J", Key.J),
                K("K", Key.K),
                K("L", Key.L),
                K(";", Key.Oem1),
                K("'", Key.OemQuotes),
                K("Enter", Key.Return, 100)
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                K("Shift", Key.LShift, 96, true),
                K("Z", Key.Z),
                K("X", Key.X),
                K("C", Key.C),
                K("V", Key.V),
                K("B", Key.B),
                K("N", Key.N),
                K("M", Key.M),
                K(",", Key.OemComma),
                K(".", Key.OemPeriod),
                K("/", Key.Oem2),
                K("Shift", Key.RShift, 120)
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                K("Ctrl", Key.LControl, 60),
                K("Win", Key.LWin),
                K("Alt", Key.LAlt, 60, true),
                K("Space", Key.Space, 252, true),
                K("Alt", Key.RAlt, 60, true),
                K("Win", Key.RWin),
                K("Menu", Key.Apps, 60),
                K("Ctrl", Key.RControl, 60)
            });

            foreach (var bind in AppState.Bindings)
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
                K("Print Screen", Key.PrintScreen),
                K("Scroll Lock", Key.Scroll),
                K("Pause", Key.Pause)
            });

            // Ряд Insert, Home, Page Up
            Second.Add(new ObservableCollection<KeyModel>
            {
                K("Insert", Key.Insert),
                K("Home", Key.Home),
                K("Page Up", Key.PageUp)
            });

            // Ряд Delete, End, Page Down
            Second.Add(new ObservableCollection<KeyModel>
            {
                K("Delete", Key.Delete),
                K("End", Key.End),
                K("Page Down", Key.PageDown)
            });

            // Порожній рядок для відступу між блоком навігації і стрілками
            Second.Add(new ObservableCollection<KeyModel>());

            // Ряд стрілки вгору
            Second.Add(new ObservableCollection<KeyModel>
            {
                K("↑", Key.Up)
            });

            // Ряд стрілки вліво, вниз, вправо
            Second.Add(new ObservableCollection<KeyModel>
            {
                K("←", Key.Left),
                K("↓", Key.Down),
                K("→", Key.Right)
            });

            // Позначення клавіш, що вже прив’язані
            foreach (var bind in AppState.Bindings)
            {
                foreach (var row in Second)
                {
                    var keyModel = row.FirstOrDefault(k => (int)k.Key == bind.KeyCode);
                    if (keyModel != null)
                        keyModel.IsAssigned = true;
                }
            }
        }
        private void InitNumPad(bool isNumLockOn)
        {
            NumRows.Clear();

            NumRows.Add(new());

            if (isNumLockOn)
            {
                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Num", Key.NumLock),
                    K("/", Key.Divide),
                    K("*", Key.Multiply),
                    K("-", Key.Subtract)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("7", Key.NumPad7),
                    K("8", Key.NumPad8),
                    K("9", Key.NumPad9),
                    K("+", Key.None)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("4", Key.NumPad4),
                    K("5", Key.NumPad5),
                    K("6", Key.NumPad6),
                    K("+", Key.Add, isTall: true)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("1", Key.NumPad1),
                    K("2", Key.NumPad2),
                    K("3", Key.NumPad3),
                    K("Enter", Key.Enter)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("0", Key.NumPad0, width: 84),
                    K(".", Key.Decimal),
                    K("Enter", Key.Enter, isTall: true)
                });
            }
            else
            {
                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Num", Key.NumLock),
                    K("/", Key.Divide),
                    K("*", Key.Multiply),
                    K("-", Key.Subtract)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Home", Key.Home),
                    K("↑", Key.Up),
                    K("Page Up", Key.PageUp),
                    K("+", Key.None)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("←", Key.Left),
                    K("Clear", Key.Clear),
                    K("→", Key.Right),
                    K("+", Key.Add, isTall: true)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("End", Key.End),
                    K("↓", Key.Down),
                    K("Page Down", Key.PageDown),
                    K("Enter", Key.Enter)
                });

                NumRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Insert", Key.Insert, width: 84),
                    K("Delete", Key.Delete),
                    K("Enter", Key.Enter, isTall: true)
                });
            }

            foreach (var bind in AppState.Bindings)
            {
                foreach (var row in NumRows)
                {
                    var keyModel = row.FirstOrDefault(k => (int)k.Key == bind.KeyCode);
                    if (keyModel != null)
                        keyModel.IsAssigned = true;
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
            if (_duplicateMap != null && _duplicateMap.TryGetValue(keyModel.Key, out var duplicates))
            {
                foreach (var key in duplicates)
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
        private ObservableCollection<KeyModel> CreateRow(params (string label, Key key, double width, bool isSystem)[] keys)
        {
            var row = new ObservableCollection<KeyModel>();
            foreach (var k in keys)
                row.Add(new KeyModel { Label = k.label, Key = k.key, Width = k.width, IsSystem = k.isSystem });
            return row;
        }
        private KeyModel K(
            string label,
            Key key,
            double width = 0,
            bool isSystem = false,
            bool isTall = false,
            double gapBefore = 0,
            bool isAssigned = false)
        {
            var keyModel = new KeyModel
            {
                Label = label,
                Key = key,
                Width = width > 0 ? width : 40,
                IsSystem = isSystem,
                IsTall = isTall,
                IsAssigned = isAssigned
            };

            if (gapBefore > 0)
                keyModel.GapBefore = gapBefore;

            return keyModel;
        }

        private void BuildDuplicateMap()
        {
            _duplicateMap = _duplicates.ToDictionary(
                k => k,
                k => Main.SelectMany(r => r)
                         .Concat(Second.SelectMany(r => r))
                         .Concat(NumRows.SelectMany(r => r))
                         .Where(x => x.Key == k)
                         .ToList()
            );
        }
        //private ObservableCollection<KeyModel> CreateRow(params KeyModel[] keys)
        //{
        //    var row = new ObservableCollection<KeyModel>();
        //    foreach (var k in keys)
        //        row.Add();
        //    return row;
        //}
    }
}
