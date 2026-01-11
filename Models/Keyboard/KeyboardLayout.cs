using System.Collections.Generic;

namespace Lingy.Models.Keyboard
{
    public sealed class KeyboardLayout
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public List<KeyboardSection> Sections { get; init; } = [];
    }
}
