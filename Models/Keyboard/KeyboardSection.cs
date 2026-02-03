using System.Collections.Generic;
using System.Linq;

namespace Capsoul.Models.Keyboard
{
    public sealed class KeyboardSection
    {
        public string Id { get; init; }
        public List<KeyboardRow> Rows { get; init; } = [];

        public KeyboardSection Clone()
        {
            return new KeyboardSection
            {
                Id = Id,
                Rows = Rows
                    .Select(r => r.Clone())
                    .ToList()
            };
        }

    }

}
