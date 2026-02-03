using System.Text.Json.Serialization;

namespace Capsoul.Models
{
    public class KeyTextBinding
    {
        public int KeyCode { get; set; }
        public string Text { get; set; }
        public string AltText { get; set; }

        [JsonConstructor]
        public KeyTextBinding(int keyCode, string text, string altText = "")
        {
            KeyCode = keyCode;
            Text = text;
            AltText = altText;
        }

        public KeyTextBinding() { }
    }
}
