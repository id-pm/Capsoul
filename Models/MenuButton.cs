using System;
using System.ComponentModel;

namespace Lingy.Models
{
    public class MenuButton
    {
        private string _text;
        public string Text
        {
            get { return _text; }
            set
            {
                _text = Loc.Get(value);
            }
        }
        public Type PageType { get; set; }
        public string Icon { get; set; }
        public int Panel { get; set; }
        public bool IsActive { get; set; }
    }
}
