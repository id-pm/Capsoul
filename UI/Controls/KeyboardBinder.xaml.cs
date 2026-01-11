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
using KeyModel = Lingy.Models.KeyModel;

namespace Lingy.UI.Controls
{
    public partial class KeyboardBinder : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<KeyboardSection> Sections { get; } = new();

        public ObservableCollection<ObservableCollection<KeyModel>> MainKeyboardRows { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> NavigationKeyboardRows { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> NumPadKeyboardRows { get; } = [];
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
            var d = KeyboardLayoutLoader.Load(@"C:\Users\nekit\OneDrive\Desktop\keyboard.txt");
            DataContext = this;
            InitKeyboard(d, "Default");
            bool isNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);
            InitMainKeyboard();
            InitNavigationKeyboard();
            BuildDuplicateMap();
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
            }
            //foreach (var section in layout.Sections)
            //{
            //    var keyboardSection = new KeyboardSection
            //    {
            //        Id = section.Id
            //    };

            //    foreach (var row in section.Rows)
            //    {
            //        var rowCollection = new ObservableCollection<Models.Keyboard.KeyModel>(
            //            row.Keys.Select(k =>
            //            {
            //                var keyModel = new Models.Keyboard.KeyModel
            //                {
            //                    Width = k.Width,
            //                    IsTall = k.IsTall,
            //                    IsSystem = k.IsSystem,
            //                    States = k.States.Any()
            //                        ? k.States
            //                        : new List<KeyState>
            //                        {
            //                    new KeyState
            //                    {
            //                        State = "Default",
            //                        Label = k.Label,
            //                        VirtualKey = (int)k.Key
            //                    }
            //                        }
            //                };

            //                keyModel.ApplyState(currentState);
            //                return keyModel;
            //            })
            //        );

            //        keyboardSection.Rows.Add(rowCollection);
            //    }

            //    Sections.Add(keyboardSection);
            //}
        }

        private void InitMainKeyboard()
        {
            MainKeyboardRows.Clear();

            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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
            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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

            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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

            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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

            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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

            MainKeyboardRows.Add(new ObservableCollection<KeyModel>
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
        }
        private void InitNavigationKeyboard()
        {
            NavigationKeyboardRows.Clear();

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>
            {
                K("Print\n Screen", Key.PrintScreen),
                K("Scroll\n Lock", Key.Scroll),
                K("Pause", Key.Pause)
            });

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>
            {
                K("Insert", Key.Insert),
                K("Home", Key.Home),
                K("Page\n Up", Key.PageUp)
            });

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>
            {
                K("Delete", Key.Delete),
                K("End", Key.End),
                K("Page\n Down", Key.PageDown)
            });

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>()); //Empty Row

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>
            {
                K("↑", Key.Up)
            });

            NavigationKeyboardRows.Add(new ObservableCollection<KeyModel>
            {
                K("←", Key.Left),
                K("↓", Key.Down),
                K("→", Key.Right)
            });
        }
        private void InitNumPad(bool isNumLockOn)
        {
            NumPadKeyboardRows.Clear();

            NumPadKeyboardRows.Add(new());

            if (isNumLockOn)
            {
                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Num", Key.NumLock),
                    K("/", Key.Divide),
                    K("*", Key.Multiply),
                    K("-", Key.Subtract)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("7", Key.NumPad7),
                    K("8", Key.NumPad8),
                    K("9", Key.NumPad9),
                    K("+", Key.None)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("4", Key.NumPad4),
                    K("5", Key.NumPad5),
                    K("6", Key.NumPad6),
                    K("+", Key.Add, isTall: true)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("1", Key.NumPad1),
                    K("2", Key.NumPad2),
                    K("3", Key.NumPad3),
                    K("Enter", Key.Enter)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("0", Key.NumPad0, width: 84),
                    K(".", Key.Decimal),
                    K("Enter", Key.Enter, isTall: true)
                });
            }
            else
            {
                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Num", Key.NumLock),
                    K("/", Key.Divide),
                    K("*", Key.Multiply),
                    K("-", Key.Subtract)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Home", Key.Home),
                    K("↑", Key.Up),
                    K("Page\n Up", Key.PageUp),
                    K("+", Key.None)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("←", Key.Left),
                    K("Clear", Key.Clear),
                    K("→", Key.Right),
                    K("+", Key.Add, isTall: true)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("End", Key.End),
                    K("↓", Key.Down),
                    K("Page\n Down", Key.PageDown),
                    K("Enter", Key.Enter)
                });

                NumPadKeyboardRows.Add(new ObservableCollection<KeyModel>
                {
                    K("Insert", Key.Insert, width: 84),
                    K("Delete", Key.Delete),
                    K("Enter", Key.Enter, isTall: true)
                });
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
            return MainKeyboardRows.SelectMany(row => row)
                       .Concat(NavigationKeyboardRows.SelectMany(row => row))
                       .Concat(NumPadKeyboardRows.SelectMany(row => row))
                       .Where(k => k.Key == key);
        }
        private KeyModel K(string label, Key key, double width = 0, bool isSystem = false, bool isTall = false, double gapBefore = 0)
        {
            var keyModel = new KeyModel
            {
                Label = label,
                Key = key,
                Width = width > 0 ? width : 40,
                IsSystem = isSystem,
                IsTall = isTall
            };

            if (gapBefore > 0)
                keyModel.GapBefore = gapBefore;
            if (AppState.Bindings.ContainsKey((int)key))
                keyModel.IsAssigned = true;

            return keyModel;
        }

        private void BuildDuplicateMap()
        {
            _duplicateMap = _duplicates.ToDictionary(
                k => k,
                k => MainKeyboardRows.SelectMany(r => r)
                         .Concat(NavigationKeyboardRows.SelectMany(r => r))
                         .Concat(NumPadKeyboardRows.SelectMany(r => r))
                         .Where(x => x.Key == k)
                         .ToList()
            );
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SelectedKey = ((Button)sender).DataContext as KeyModel;
        }
        
    }
}
