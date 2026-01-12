using Lingy.Models.Keyboard;
using System.IO;
using System.Text.Json;

namespace Lingy
{
    public static class KeyboardLayoutLoader
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true
        };
        public static KeyboardLayout Load(string path)
        {
            var json = File.ReadAllText(path);
            KeyboardLayout keyboardLayout = JsonSerializer.Deserialize<KeyboardLayout>(json, _options);
            keyboardLayout.BuildVirtualKeyIndex();
            return keyboardLayout;
        }
    }
}
