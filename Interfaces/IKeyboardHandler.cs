using Capsoul.Models;

namespace Capsoul.Interfaces;

interface IKeyboardHandler
{
    bool Handle(ref KeyEvent e);
}
