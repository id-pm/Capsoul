using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Lingy.Models.Keyboard
{
    public class KeyModel : INotifyPropertyChanged
    {
        public string PhysicalGroup { get; init; }
        public double Width { get; init; } = 40;
        public bool IsSystem { get; init; }
        public bool IsTall { get; init; }

        public List<KeyState> States { get; init; } = new();

        private KeyState _currentState;
        public KeyState CurrentState
        {
            get => _currentState;
            private set { _currentState = value; OnPropertyChanged(); OnPropertyChanged(nameof(Label)); OnPropertyChanged(nameof(Key)); }
        }

        public string Label => CurrentState?.Label ?? "";
        public Key Key => CurrentState != null ? (Key)CurrentState.VirtualKey : Key.None;

        public void ApplyState(string state)
        {
            CurrentState = States.FirstOrDefault(s => s.State == state) ?? States.FirstOrDefault();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
