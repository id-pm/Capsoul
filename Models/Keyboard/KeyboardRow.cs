using System.Collections.Generic;
using System.Linq;

namespace Capsoul.Models.Keyboard
{
    public sealed class KeyboardRow
    {
        public List<KeyConfig> Keys { get; init; } = [];

        public KeyboardRow Clone()
        {
            return new KeyboardRow
            {
                Keys = Keys
                    .Select(k => k.Clone())
                    .ToList()
            };
        }
    }

}
