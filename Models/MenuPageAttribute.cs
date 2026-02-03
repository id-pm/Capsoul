using System;

namespace Capsoul.Models
{
    [AttributeUsage(AttributeTargets.Class)]
    public class MenuPageAttribute(string title, string icon = null, string stateProperty = null, int order = 0, int panel = 0) : Attribute
    {
        public string Title { get; } = title;
        public string StateProperty { get; } = stateProperty;
        public string Icon { get; } = icon ?? title;
        public int Order { get; set; } = order;
        public int Panel { get; set; } = panel;
    }

}
