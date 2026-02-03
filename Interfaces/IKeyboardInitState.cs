using Capsoul.Models;
using Capsoul.Models.Keyboard;
using Capsoul.UI.Controls;
using System.Linq;
using System.Windows.Input;

namespace Capsoul.Interfaces
{
    public interface IKeyboardInitState
    {
        KeyboardInitMode Mode { get; }
        void InitKeyboard(KeyboardBinder binder, KeyboardLayout layout);
        void OnKeyClicked(KeyboardBinder keyboardBinder, KeyConfig config);
        void OnKeyDown(KeyboardBinder binder, KeyEventArgs e);
    }
}
