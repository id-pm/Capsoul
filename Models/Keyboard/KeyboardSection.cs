using System.Collections.Generic;

namespace Lingy.Models.Keyboard
{
    public sealed class KeyboardSection
    {
        public string Id { get; init; }
        public List<KeyboardRow> Rows { get; init; } = [];
    }

}
