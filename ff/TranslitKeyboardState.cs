using Lingy.Interfaces;
using Lingy.Models;
using Lingy.Models.Keyboard;
using Lingy.UI.Controls;
using System;
using System.Linq;
using Key = Lingy.Models.Key;

namespace Lingy.ff
{
    internal class TranslitKeyboardState : IKeyboardInitState
    {
        public KeyboardInitMode Mode => KeyboardInitMode.Translit;

        public void InitKeyboard(KeyboardBinder binder, KeyboardLayout layout)
        {
            binder.Sections.Clear();
            var mainSection = layout.Sections.FirstOrDefault(x => x.Id.Equals("main", System.StringComparison.CurrentCultureIgnoreCase));
            if (mainSection == null) return;
            foreach (var row in mainSection.Rows)
                foreach (var key in row.Keys)
                    if (key.Key == Key.CapsLock)
                        key.IsSystem = true;
                    else
                        key.Label = "";
            binder.Sections.Add(mainSection);
        }

        public void OnKeyClicked(KeyboardBinder keyboardBinder, KeyConfig config)
        {
            
        }
    }
}
