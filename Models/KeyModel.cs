using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Lingy.Models
{
    public class KeyModel : INotifyPropertyChanged
    {
        private bool _isPressed;
        private bool _isAssigned;
        public string Label { get; set; }        // Текст клавіші
        public Key Key { get; set; }             // Системна клавіша
        public double Width { get; set; } = 40;  // Ширина кнопки
        public bool IsPressed
        {
            get => _isPressed;
            set
            {
                if (_isPressed != value)
                {
                    _isPressed = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsSystem { get; set; }
        public bool IsAssigned
        {
            get => _isAssigned;
            set
            {
                if (_isAssigned != value)
                {
                    _isAssigned = value;
                    OnPropertyChanged();
                }
            }
        } 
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
