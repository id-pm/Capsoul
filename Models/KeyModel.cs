using System.Windows;

namespace Lingy.Models
{
    public class KeyModel
    {
        public string Label { get; set; }        // Текст клавіші
        public Key Key { get; set; }             // Системна клавіша
        public double Width { get; set; } = 40;  // Ширина кнопки
        public bool IsPressed { get; set; }      // Чи натиснута
        public double GapBefore
        {
            get
            {
                return Margin.Left - 2;
            }
            set
            {
                Margin = new Thickness(value + 2, 2, 2, 2);
            }
        }
        public Thickness Margin { get; set; } = new Thickness(2);
        public bool IsTall { get; set; }
    }
}
