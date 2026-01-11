using Lingy.Models;
using Lingy.Models.Keyboard;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Controls;
using KeyModel = Lingy.Models.Keyboard.KeyModel;

namespace Lingy
{
    public static class KeyboardLayoutLoader
    {
        public static KeyboardLayout Load(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<KeyboardLayout>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
    public partial class KeyboardBinder : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<ObservableCollection<KeyModel>> MainKeyboardRows { get; } = new();
        public ObservableCollection<ObservableCollection<KeyModel>> NavigationKeyboardRows { get; } = new();
        public ObservableCollection<ObservableCollection<KeyModel>> NumPadKeyboardRows { get; } = new();

        public KeyboardBinder()
        {
            DataContext = this;

            // Завантажуємо конфіг
            var layout = LoadLayout("Layouts/full_us.json");
            //InitKeyboard(layout, currentState: "Default");

            //Loaded += (s, e) =>
            //{
            //    var window = Window.GetWindow(this);
            //    if (window != null)
            //        window.PreviewKeyDown += Window_KeyDown;
            //};
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private KeyboardLayout LoadLayout(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<KeyboardLayout>(json)!;
        }

        

        // Для перемикання станів (NumLock, Fn і т.д.)
        public void ApplyState(string state)
        {
            foreach (var key in MainKeyboardRows.SelectMany(r => r)
                         .Concat(NavigationKeyboardRows.SelectMany(r => r))
                         .Concat(NumPadKeyboardRows.SelectMany(r => r)))
            {
                key.ApplyState(state);
            }
        }
    }

}
