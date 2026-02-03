using System.Collections.Generic;

namespace Capsoul.Models
{
    public class LayoutCacheModel
    {
        public string Signature { get; set; }
        public Dictionary<string, Dictionary<char, KeyInfo>> ReversePerLayout { get; set; }
        public Dictionary<string, (char[] Letters, string ISO)> LayoutInfo { get; set; }
    }
}
