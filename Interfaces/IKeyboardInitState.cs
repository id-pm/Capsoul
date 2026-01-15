using Lingy.Models;
using Lingy.Models.Keyboard;
using Lingy.UI.Controls;

namespace Lingy.Interfaces
{
    public interface IKeyboardInitState
    {
        KeyboardInitMode Mode { get; }
        void InitKeyboard(KeyboardBinder binder, KeyboardLayout layout);
        void OnKeyClicked(KeyboardBinder keyboardBinder, KeyConfig config);
    }
}
