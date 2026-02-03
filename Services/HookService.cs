using Capsoul;
using Capsoul.Interfaces;
using Capsoul.Models;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using static Capsoul.Win32.Keyboard;

internal sealed class HookService : IAppService
{
    private LowLevelKeyboardProc _proc;
    private nint _hookId;

    private KeyEvent _ctx = new();

    private bool _capsLockState = false;
    private bool combination = false;

    private readonly List<IKeyboardHandler> _tempHandlers = [];
    private IKeyboardHandler[] _handlers;

    private readonly Lock _freezeLock = new();

    private int _count;

    public HookService()
    {
        AppState.Instance.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(AppState.GameMode) ||
                e.PropertyName == nameof(AppState.IsGameActive))
            {
                ApplyHookState();
            }
        };
    }

    private void ApplyHookState()
    {
        if (AppState.Instance.GameMode && AppState.Instance.IsGameActive)
        {
            if (IsRunning) _ = StopAsync();
        }
        else
        {
            if (!IsRunning) _ = StartAsync();
        }
    }

    private void Instance_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if(e.PropertyName == nameof(AppState.Instance.GameMode))
        {

        }
    }

    #region IAppService
    public bool IsRunning { get; private set; }

    public async Task StartAsync(CancellationToken token = default)
    {
        IsRunning = true;
        _proc = HookCallback;
        _hookId = SetHook(_proc);
    }
    public async Task StopAsync(CancellationToken token = default)
    {
        if (!IsRunning) return;
        UnhookWindowsHookEx(_hookId);
        IsRunning = false;
    }
    #endregion

    public void Subscribe(IKeyboardHandler handler)
    {
        ArgumentNullException.ThrowIfNull(handler);

        lock (_freezeLock)
        {
            if (!_tempHandlers.Contains(handler))
            {
                _tempHandlers.Add(handler);
                FreezeHandlers();
            }
        }
    }
    public void Unsubscribe(IKeyboardHandler handler)
    {
        if (handler == null) return;
        lock (_freezeLock)
        {
            if (_tempHandlers.Remove(handler))
            {
                FreezeHandlers();
            }
        }
    }
    private void FreezeHandlers()
    {
        var newArray = _tempHandlers.ToArray();
        Interlocked.Exchange(ref _handlers, newArray);
        _count = newArray.Length;
    }
    private nint HookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode < 0)
            return CallNextHookEx(_hookId, nCode, wParam, lParam);

        int vkCode = Marshal.ReadInt32(lParam);

        bool injected = (Marshal.ReadInt32(lParam, 8) & LLKHF_INJECTED) != 0;
        if (injected) return CallNextHookEx(_hookId, nCode, wParam, lParam);

        if (vkCode == (int)Key.CapsLock && wParam == WM_KEYDOWN)
        {
            _capsLockState = true;
            return (nint)1;
        }

        if (!_capsLockState) 
            return CallNextHookEx(_hookId, nCode, wParam, lParam);

        _ctx.VkCode = vkCode;
        _ctx.Message = wParam;
        bool handleBool = false;
        for (int i = 0; i < _count; i++)
        {
            if (_handlers[i].Handle(ref _ctx))
            {
                combination = handleBool = true;
            }
        }

        if (vkCode == (int)Key.CapsLock && wParam == WM_KEYUP)
        {
            if (!combination)
            {
                ToggleCapsLock();
            }

            combination = _capsLockState = false;
            return (nint)1;
        }

        if (handleBool)
            return (nint)1;

        return CallNextHookEx(_hookId, nCode, wParam, lParam);
    }
}
