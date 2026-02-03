using Capsoul.Services;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Capsoul.Models.Keyboard
{
    public sealed class KeyConfig : INotifyPropertyChanged
    {
        public string Id { get; set; }
        public string Group { get; init; }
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
        public bool IsEmpty => string.IsNullOrEmpty(Id);
        public bool IsTall { get; init; }
        private string _label;
        public string Label
        {
            get => _label??Id;
            set
            {
                if (_label != value)
                {
                    _label = value;
                    OnPropertyChanged();
                }
            }
        }
        public Key Key => (Key)(CurrentState?.VirtualKey ?? 0);

        private KeyState _currentState;
        public KeyState CurrentState
        {
            get => _currentState;
            private set
            {
                if (_currentState == value) return;
                _currentState = value;
                Label = _currentState.Label;
            }
        }

        private List<KeyState> _states;
        private bool _isPressed;
        private bool _isAssigned;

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

        public TextPair Text
        {
            get
            {
                if (!_isAssigned) return null;
                BindDictionaryService.Instance.TryGetValue((int)this.Key, out TextPair value);
                return value;
            }
        }
        public void ApplyState(string state)
        {
            IsPressed = false;
            var newState = States.FirstOrDefault(s => s.State == state);
            if (newState != null)
            {
                CurrentState = newState;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public KeyConfig Clone()
        {
            return new KeyConfig
            {
                Id = Id,
                Group = Group,
                Width = Width,
                Margin = new Thickness(
                    Margin.Left,
                    Margin.Top,
                    Margin.Right,
                    Margin.Bottom),

                IsSystem = false,
                IsTall = IsTall,

                States = States
            };
        }

    }

}
