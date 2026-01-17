using Lingy.ff;
using Lingy.Interfaces;
using System;
using System.Collections.Generic;

namespace Lingy.Models
{
    public class KeyboardInitializer
    {
        public static Func<IKeyboardInitState> SetMode(KeyboardInitMode mode)
        {
            if (!_stateFactory.TryGetValue(mode, out var factory))
                throw new ArgumentOutOfRangeException(nameof(mode));
            return factory;
        }
        private static readonly Dictionary<KeyboardInitMode, Func<IKeyboardInitState>> _stateFactory = new()
        {
            { KeyboardInitMode.Bind, () => new BindKeyboardState() },
            { KeyboardInitMode.Translit, () => new TranslitKeyboardState() }
        };
    }
    public enum KeyboardInitMode
    {
        Translit,
        Bind,
    }

}
