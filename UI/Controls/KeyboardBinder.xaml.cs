using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
using Lingy.Models;
using Key = Lingy.Models.Key;

namespace Lingy.UI.Controls
{
    public partial class KeyboardBinder : UserControl
    {
        public ObservableCollection<ObservableCollection<KeyModel>> Main { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> Second { get; } = [];
        public ObservableCollection<ObservableCollection<KeyModel>> NumRows { get; } = [];
        public KeyboardLayoutMode LayoutMode
        {
            get => _layoutMode;
            set
            {
                _layoutMode = value;
                InitKeyboard(); // перебудова клавіатури
            }
        }
        private KeyboardLayoutMode _layoutMode = KeyboardLayoutMode.Compact;

        public KeyboardBinder()
        {
            InitializeComponent();
            DataContext = this;
            InitKeyboard();
            InitKeyboard2();
            InitKeyboard3();
            // Перехоплення глобальних клавіш
            Loaded += (s, e) =>
            {
                //Window window = Window.GetWindow(this);
                //if (window != null)
                //{
                //    window.PreviewKeyDown += Window_KeyDown;
                //    window.PreviewKeyUp += Window_KeyUp;
                //}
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
                new KeyModel { Label = "F8", Key = Key.F8 , GapBefore = 24},
                new KeyModel { Label = "F9", Key = Key.F9 },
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
                new KeyModel { Label = "-", Key = Key.D0 },
                new KeyModel { Label = "+", Key = Key.D0 },
                new KeyModel { Label = "Backspace", Width = 88 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Tab", Key = Key.Tab, Width = 60 },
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
                new KeyModel { Label = "{", Key = Key.P },
                new KeyModel { Label = "}", Key = Key.P },
                new KeyModel { Label = "\\", Key = Key.Enter, Width = 68 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Caps Lock", Key = Key.LShift, Width = 72},
                new KeyModel { Label = "A", Key = Key.Z },
                new KeyModel { Label = "S", Key = Key.X },
                new KeyModel { Label = "D", Key = Key.C },
                new KeyModel { Label = "F", Key = Key.C },
                new KeyModel { Label = "G", Key = Key.V },
                new KeyModel { Label = "H", Key = Key.B },
                new KeyModel { Label = "J", Key = Key.N },
                new KeyModel { Label = "K", Key = Key.N },
                new KeyModel { Label = "L", Key = Key.M },
                new KeyModel { Label = ";", Key = Key.M },
                new KeyModel { Label = "'", Key = Key.M },
                new KeyModel { Label = "Enter", Key = Key.RShift, Width = 100 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Shift", Key = Key.LShift, Width = 96 },
                new KeyModel { Label = "Z", Key = Key.Z },
                new KeyModel { Label = "X", Key = Key.X },
                new KeyModel { Label = "C", Key = Key.C },
                new KeyModel { Label = "V", Key = Key.V },
                new KeyModel { Label = "B", Key = Key.B },
                new KeyModel { Label = "N", Key = Key.N },
                new KeyModel { Label = "M", Key = Key.M },
                new KeyModel { Label = "<", Key = Key.M },
                new KeyModel { Label = ">", Key = Key.M },
                new KeyModel { Label = "?", Key = Key.M },
                new KeyModel { Label = "Shift", Key = Key.RShift, Width = 120 },
            });

            Main.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "Ctrl",  Width = 60 },
                new KeyModel { Label = "Win" },
                new KeyModel { Label = "Alt", Key = Key.LAlt, Width = 60 },
                new KeyModel { Label = "Space", Key = Key.Space, Width = 252 },
                new KeyModel { Label = "Alt", Key = Key.RAlt, Width = 60 },
                new KeyModel { Label = "Win" },
                new KeyModel { Label = "Cnt",  Width = 60 },
                new KeyModel { Label = "Ctrl", Width = 60 },
            });
        }

        private void InitKeyboard2()
        {
            Second.Clear();

            Second.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Print Screen",Key=Key.Insert},
                new KeyModel{Label="Scroll Lock",Key=Key.Home},
                new KeyModel{Label="Pause",Key=Key.PageUp},
            });

            Second.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Insert",Key=Key.Insert},
                new KeyModel{Label="Home",Key=Key.Home},
                new KeyModel{Label="PageUp",Key=Key.PageUp},
            });
            Second.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Delete",Key=Key.Delete},
                new KeyModel{Label="End",Key=Key.End},
                new KeyModel{Label="PageDown",Key=Key.PageDown},
            });
            Second.Add(new ObservableCollection<KeyModel>());

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "↑", Key = Key.Escape},
            });

            Second.Add(new ObservableCollection<KeyModel>
            {
                new KeyModel { Label = "←", Key = Key.Escape},
                new KeyModel { Label = "↓", Key = Key.Escape},
                new KeyModel { Label = "→", Key = Key.Escape},
            });
        }
        private void InitKeyboard3()
        {
            NumRows.Clear();
            NumRows.Add(new());
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="Num",Key=Key.N},
                new KeyModel{Label="/",Key=Key.Divide},
                new KeyModel{Label="*",Key=Key.Multiply},
                new KeyModel{Label="-",Key=Key.Subtract},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="7",Key=Key.NumPad7},
                new KeyModel{Label="8",Key=Key.NumPad8},
                new KeyModel{Label="9",Key=Key.NumPad9},
                new KeyModel{Label="+",Key=Key.Add},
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
                new KeyModel{Label="Enter",Key=Key.Enter},
            });
            NumRows.Add(new ObservableCollection<KeyModel> {
                new KeyModel{Label="0",Key=Key.NumPad0,Width=84},
                new KeyModel{Label=".",Key=Key.Decimal},
                new KeyModel{Label="Enter",Key=Key.Enter, IsTall = true},
            });
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            foreach (var row in Main)
            {
                //var key = row.FirstOrDefault(k => k.Key == e.Key);
                //if (key != null)
                //    key.IsPressed = true;
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            foreach (var row in Main)
            {
                //var key = row.FirstOrDefault(k => k.Key == e.Key);
                //if (key != null)
                //    key.IsPressed = false;
            }
        }
    }
}
