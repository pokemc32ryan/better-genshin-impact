using System;
using System.Threading;
using BetterGenshinImpact.GameTask.Runtime;
using Vanara.PInvoke;

namespace BetterGenshinImpact.Mac.Platform;

/// <summary>
/// macOS PlayCover Genshin Impact window implementation of <see cref="IGameWindow"/>.
/// Handle stores the macOS CGWindowID.
/// </summary>
public sealed class MacGameWindow : IGameWindow
{
    private readonly uint _windowId;
    private readonly Timer _viewportTimer;
    private GameViewport _lastViewport;
    private bool _disposed;

    public MacGameWindow(nint windowId)
    {
        _windowId = (uint)windowId;
        if (MacNative.bgi_mac_get_window_info(_windowId, out var info) == 0)
        {
            throw new InvalidOperationException($"无法获取 macOS 窗口信息 (CGWindowID={_windowId})");
        }

        ProcessId = info.Pid;
        ProcessName = string.IsNullOrWhiteSpace(info.OwnerName) ? "GenshinImpact" : info.OwnerName;
        BundleId = info.BundleId;
        _lastViewport = BuildViewport(info);

        _viewportTimer = new Timer(PollViewport, null, 500, 500);
    }

    public nint Handle => (nint)_windowId;

    public int ProcessId { get; }

    public string ProcessName { get; }

    public string BundleId { get; }

    public GameViewport Viewport
    {
        get
        {
            if (MacNative.bgi_mac_get_window_info(_windowId, out var info) != 0)
            {
                _lastViewport = BuildViewport(info);
            }
            return _lastViewport;
        }
    }

    public bool IsAlive => MacNative.bgi_mac_is_window_alive(_windowId) != 0;

    public bool IsForeground => MacNative.bgi_mac_is_window_foreground(_windowId) != 0;

    public bool IsMinimized => MacNative.bgi_mac_is_window_minimized(_windowId) != 0;

    public bool RequiresForeground => true;

    public event EventHandler? ViewportChanged;

    public void Activate()
    {
        MacNative.bgi_mac_activate_window(_windowId);
    }

    private static GameViewport BuildViewport(BgiMacWindowInfo info)
    {
        double scale = info.BackingScale > 0 ? info.BackingScale : 1.0;
        double contentY = info.Y + info.ContentOffsetY;
        double contentH = Math.Max(1.0, info.Height - info.ContentOffsetY);

        int left = (int)Math.Round(info.X * scale);
        int top = (int)Math.Round(contentY * scale);
        int width = (int)Math.Round(info.Width * scale);
        int height = (int)Math.Round(contentH * scale);

        return new GameViewport(new RECT(left, top, left + width, top + height), (float)scale);
    }

    private void PollViewport(object? state)
    {
        if (_disposed) return;
        if (MacNative.bgi_mac_get_window_info(_windowId, out var info) == 0) return;

        var current = BuildViewport(info);
        if (current != _lastViewport)
        {
            _lastViewport = current;
            ViewportChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _viewportTimer.Dispose();
    }
}
