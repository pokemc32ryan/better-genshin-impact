using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Vanara.PInvoke;

namespace BetterGenshinImpact.Mac.Platform;

/// <summary>
/// macOS global hotkey manager backed by CGEventTap (listen-only).
/// Works even when PlayCover Genshin Impact is the foreground window.
/// </summary>
public sealed class MacHotkeyService : IDisposable
{
    private readonly ConcurrentDictionary<(User32.VK Key, ulong ModMask), Action> _bindings = new();
    private readonly BgiMacHotkeyCallback _nativeCallback;
    private nint _tapHandle;
    private bool _disposed;

    // CGEventFlags masks
    public const ulong MaskShift = 0x00020000;
    public const ulong MaskControl = 0x00040000;
    public const ulong MaskAlt = 0x00080000;
    public const ulong MaskCommand = 0x00100000;
    private const ulong AllModMask = MaskShift | MaskControl | MaskAlt | MaskCommand;

    public event Action<User32.VK, ulong, bool>? KeyEvent;

    public MacHotkeyService()
    {
        _nativeCallback = OnNativeKeyEvent;
    }

    public bool IsRunning => _tapHandle != 0;

    public bool Start()
    {
        if (_tapHandle != 0) return true;
        _tapHandle = MacNative.bgi_mac_hotkey_tap_start(_nativeCallback);
        return _tapHandle != 0;
    }

    public void Stop()
    {
        if (_tapHandle != 0)
        {
            MacNative.bgi_mac_hotkey_tap_stop(_tapHandle);
            _tapHandle = 0;
        }
    }

    public void Register(User32.VK key, ulong modifiers, Action handler)
    {
        _bindings[(key, modifiers & AllModMask)] = handler;
    }

    public void Unregister(User32.VK key, ulong modifiers)
    {
        _bindings.TryRemove((key, modifiers & AllModMask), out _);
    }

    public void Clear() => _bindings.Clear();

    private void OnNativeKeyEvent(ushort keyCode, ulong modifiers, int isDown)
    {
        if (!MacKeyMap.TryToVk(keyCode, out var vk)) return;
        ulong mods = modifiers & AllModMask;
        KeyEvent?.Invoke(vk, mods, isDown != 0);

        if (isDown != 0 && _bindings.TryGetValue((vk, mods), out var action))
        {
            try { action(); } catch { /* ignore */ }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
    }
}
