using System;

namespace Lingy.Models
{
    [AttributeUsage(AttributeTargets.Class)]
    public class MenuPageAttribute : Attribute
    {
        public string Title { get; }
        public string Icon { get; }
        public int Order { get; set; }
        public int Panel { get; set; }

        public MenuPageAttribute(string title, string icon = null, int order = 0, int panel = 0)
        {
            Title = title;
            Icon = icon ?? title;
            Order = order;
            Panel = panel;
        }
    }

}
