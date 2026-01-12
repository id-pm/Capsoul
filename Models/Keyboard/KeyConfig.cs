using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace Lingy.Models.Keyboard
{
    public sealed class KeyConfig : INotifyPropertyChanged
    {
        public string Id { get; set; }
        public double Width { get; init; } = 40;
        public Thickness Margin { get; set; } = new Thickness(2);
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
        public bool IsSystem { get; init; }
        public bool IsAssigned { get; set; }
        public bool IsPressed { get; set; }
        public bool IsEmpty => string.IsNullOrEmpty(Id);
        public bool IsTall { get; init; }

        public string Label => CurrentState?.Label ?? Id;
        public Key Key => (Key)(CurrentState?.VirtualKey ?? 0);

        private KeyState _currentState;
        public KeyState CurrentState
        {
            get => _currentState;
            private set
            {
                if (_currentState == value) return;
                _currentState = value;
                OnPropertyChanged(nameof(CurrentState));
                OnPropertyChanged(nameof(Label));
                OnPropertyChanged(nameof(Key));
            }
        }

        private List<KeyState> _states;
        public List<KeyState> States
        {
            get => _states;
            init
            {
                _states = value;
                if (_states != null && _states.Count > 0)
                {
                    CurrentState = _states[0];
                }
            }
        }


        public void ApplyState(KeyboardState state)
        {
            var newState = States.FirstOrDefault(s => s.State == state.ToString());
            if (newState != null)
            {
                CurrentState = newState;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
