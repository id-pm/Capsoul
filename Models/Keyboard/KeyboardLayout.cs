using System.Collections.Generic;
using System.Linq;

namespace Capsoul.Models.Keyboard
{
    public sealed class KeyboardLayout
    {
        public string Id { get; init; }
        public string Name { get; init; }
        public List<KeyboardSection> Sections { get; init; } = [];
        public Dictionary<Key, List<KeyConfig>> KeysByVirtualKey = [];
        public void BuildVirtualKeyIndex()
        {
            KeysByVirtualKey.Clear();

            foreach (var section in Sections)
                foreach (var row in section.Rows)
                    foreach (var key in row.Keys)
                    {
                        if (key.States == null || key.States.Count == 0)
                            continue;

                        foreach (var state in key.States)
                        {
                            Key keyValue = (Key)state.VirtualKey;
                            if (!KeysByVirtualKey.TryGetValue(keyValue, out var list))
                            {
                                list = [];
                                KeysByVirtualKey[keyValue] = list;
                            }
                            if (!list.Contains(key))
                            {
                                list.Add(key);
                            }
                        }
                        
                    }
        }
        public KeyboardLayout Clone()
        {
            List<KeyboardSection> sections = [];
            var newLayout = new KeyboardLayout
            {
                Id = Id,
                Name = Name,
                Sections = Sections
                    .Select(s => s.Clone())
                    .ToList(),

            };
            newLayout.BuildVirtualKeyIndex();
            return newLayout;
        }

    }
}
