using Capsoul.Interfaces;
using Capsoul.Models;
using System;
using System.Threading;
using System.Threading.Tasks;
using static Capsoul.Win32.Keyboard;

namespace Capsoul.Services
{
    abstract class AbstractHandler : IAppService, IKeyboardHandler
    {
        internal HookService _hook;

        #region IAppService
        public bool IsRunning { get; private set; }

        private bool _isEnabled = true;
        public bool IsEnabled 
        { 
            get => _isEnabled;
            set
            {
                if (_isEnabled == value) return;
                _isEnabled = value;
                if (_isEnabled) _ = StartAsync();
                else _ = StopAsync();
            }
        } 

        public async Task StartAsync(CancellationToken token = default)
        {
            if (IsRunning || !IsEnabled) return;
            _hook.Subscribe(this);
            IsRunning = true;
        }

        public async Task StopAsync(CancellationToken token = default)
        {
            if(!IsRunning) return;
            _hook?.Unsubscribe(this);
            IsRunning = false;
        }
        #endregion
        protected AbstractHandler(HookService hook, string propertyName)
        {
            _hook = hook;

            var prop = typeof(AppState).GetProperty(propertyName) ??
                       throw new ArgumentException($"Property {propertyName} not found in AppState");

            if (prop.PropertyType != typeof(bool))
                throw new ArgumentException($"Property {propertyName} must be of type bool");

            var getter = (Func<AppState, bool>)Delegate.CreateDelegate(
                typeof(Func<AppState, bool>),
                prop.GetGetMethod());

            _isEnabled = getter(AppState.Instance);

            AppState.Instance.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == propertyName)
                {
                    this.IsEnabled = getter(AppState.Instance);
                }
            };
        }


        public bool Handle(ref KeyEvent e)
        {
            return e.Message switch
            {
                WM_KEYDOWN => OnKeyDown(ref e),
                WM_KEYUP => OnKeyUp(ref e),
                _ => false
            };
        }

        protected virtual bool OnKeyDown(ref KeyEvent e) => false;
        protected virtual bool OnKeyUp(ref KeyEvent e) => false;
        protected virtual bool OnSysKeyUp(ref KeyEvent e) => false;
        protected virtual bool OnSysKeyDown(ref KeyEvent e) => false;
        
    }
}
