using Lingy.Interfaces;
using Lingy.Models;
using Lingy.Models.Keyboard;
using Lingy.UI.Controls;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Key = Lingy.Models.Key;

namespace Lingy.ff
{
    public sealed class BindKeyboardState : IKeyboardInitState
    {
        public KeyboardInitMode Mode => KeyboardInitMode.Bind;

        public void InitKeyboard( KeyboardBinder binder, KeyboardLayout layout)
        {
            binder.Sections.Clear();
            foreach (var section in layout.Sections)
            {
                binder.Sections.Add(section);
                foreach (var row in section.Rows)
                    foreach (var key in row.Keys)
                    {
                        if (string.IsNullOrEmpty(key.Group)) continue;
                        if (!binder.DictionaryKeysByState.TryGetValue(key.Group, out var list))
                        {
                            list = [];
                            binder.DictionaryKeysByState[key.Group] = list;
                        }

                        if (!list.Contains(key))
                            list.Add(key);
                    }
            }
            binder.DictionaryKeys = layout.KeysByVirtualKey;
            foreach (var systemKey in AppState.Instance.SystemKeys)
            {
                if (binder.DictionaryKeys.TryGetValue(systemKey, out var list))
                {
                    foreach (var key in list)
                    {
                        key.IsSystem = true;
                    }
                }
            }
            foreach (KeyTextBinding bind in AppState.Bindings)
            {
                if (binder.DictionaryKeys.TryGetValue((Key)bind.KeyCode, out var list))
                {
                    foreach (var key in list)
                    {
                        key.IsAssigned = true;
                    }
                }
            }
            Window window = Window.GetWindow(binder);
            if (window != null)
            {
                window.PreviewKeyDown += (s, e) =>
                {
                    OnKeyDown(binder, e);
                };
            }
        }

        private static void OnKeyDown(KeyboardBinder binder, KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.System || !binder.IsClicked)
                return;

            Key keyCode = (Key)KeyInterop.VirtualKeyFromKey(e.Key);

            if (AppState.Instance.SystemKeys.Contains(keyCode))
                return;

            if (keyCode == Key.NumLock)
                binder.IsNumLockOn = Keyboard.IsKeyToggled(System.Windows.Input.Key.NumLock);

            if (binder.DictionaryKeys.TryGetValue(keyCode, out var list))
                binder.SelectedKey = list.FirstOrDefault();
        }
        public void OnKeyClicked(KeyboardBinder binder, KeyConfig key)
        {
            if (AppState.Instance.SystemKeys.Contains(key.Key))
                return;

            binder.SelectedKey = key;
        }
    }
}
