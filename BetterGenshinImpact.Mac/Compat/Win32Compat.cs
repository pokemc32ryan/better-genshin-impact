using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using BetterGenshinImpact.Mac.Platform;

namespace Vanara.PInvoke;

[StructLayout(LayoutKind.Sequential)]
public struct RECT : IEquatable<RECT>
{
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;

    public RECT(int left, int top, int right, int bottom)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    public RECT(Rectangle r) : this(r.Left, r.Top, r.Right, r.Bottom) { }

    public int left { readonly get => Left; set => Left = value; }
    public int top { readonly get => Top; set => Top = value; }
    public int right { readonly get => Right; set => Right = value; }
    public int bottom { readonly get => Bottom; set => Bottom = value; }

    public int X { readonly get => Left; set { Right -= (Left - value); Left = value; } }
    public int Y { readonly get => Top; set { Bottom -= (Top - value); Top = value; } }
    public int Width { readonly get => Right - Left; set => Right = value + Left; }
    public int Height { readonly get => Bottom - Top; set => Bottom = value + Top; }
    public readonly bool IsEmpty => Left == 0 && Top == 0 && Right == 0 && Bottom == 0;
    public readonly POINT Location => new(Left, Top);
    public readonly SIZE Size => new(Width, Height);

    public static readonly RECT Empty = default;

    public readonly bool Equals(RECT other) => Left == other.Left && Top == other.Top && Right == other.Right && Bottom == other.Bottom;
    public override readonly bool Equals(object? obj) => obj is RECT r && Equals(r);
    public override readonly int GetHashCode() => HashCode.Combine(Left, Top, Right, Bottom);
    public static bool operator ==(RECT a, RECT b) => a.Equals(b);
    public static bool operator !=(RECT a, RECT b) => !a.Equals(b);

    public static implicit operator Rectangle(RECT r) => new(r.Left, r.Top, r.Width, r.Height);
    public static implicit operator RECT(Rectangle r) => new(r);
    public override readonly string ToString() => $"{{Left={Left},Top={Top},Right={Right},Bottom={Bottom}}}";
}

[StructLayout(LayoutKind.Sequential)]
public struct POINT : IEquatable<POINT>
{
    public int X;
    public int Y;
    public int x { readonly get => X; set => X = value; }
    public int y { readonly get => Y; set => Y = value; }

    public POINT(int x, int y) { X = x; Y = y; }
    public readonly bool Equals(POINT other) => X == other.X && Y == other.Y;
    public override readonly bool Equals(object? obj) => obj is POINT p && Equals(p);
    public override readonly int GetHashCode() => HashCode.Combine(X, Y);
    public static bool operator ==(POINT a, POINT b) => a.Equals(b);
    public static bool operator !=(POINT a, POINT b) => !a.Equals(b);
    public static implicit operator Point(POINT p) => new(p.X, p.Y);
    public static implicit operator POINT(Point p) => new(p.X, p.Y);
}

[StructLayout(LayoutKind.Sequential)]
public struct SIZE : IEquatable<SIZE>
{
    public int cx;
    public int cy;
    public int Width { readonly get => cx; set => cx = value; }
    public int Height { readonly get => cy; set => cy = value; }
    public SIZE(int w, int h) { cx = w; cy = h; }
    public readonly bool Equals(SIZE other) => cx == other.cx && cy == other.cy;
    public override readonly bool Equals(object? obj) => obj is SIZE s && Equals(s);
    public override readonly int GetHashCode() => HashCode.Combine(cx, cy);
    public static bool operator ==(SIZE a, SIZE b) => a.Equals(b);
    public static bool operator !=(SIZE a, SIZE b) => !a.Equals(b);
}

public readonly struct HWND : IEquatable<HWND>
{
    private readonly nint _handle;
    public HWND(nint handle) => _handle = handle;
    public static readonly HWND NULL = new(0);
    public bool IsNull => _handle == 0;
    public nint DangerousGetHandle() => _handle;
    public static implicit operator nint(HWND h) => h._handle;
    public static implicit operator HWND(nint h) => new(h);
    public bool Equals(HWND other) => _handle == other._handle;
    public override bool Equals(object? obj) => obj is HWND h && Equals(h);
    public override int GetHashCode() => _handle.GetHashCode();
    public static bool operator ==(HWND a, HWND b) => a._handle == b._handle;
    public static bool operator !=(HWND a, HWND b) => a._handle != b._handle;
}

public static class User32
{
    public enum VK : ushort
    {
        VK_LBUTTON = 0x01,
        VK_RBUTTON = 0x02,
        VK_CANCEL = 0x03,
        VK_MBUTTON = 0x04,
        VK_XBUTTON1 = 0x05,
        VK_XBUTTON2 = 0x06,
        VK_BACK = 0x08,
        VK_TAB = 0x09,
        VK_CLEAR = 0x0C,
        VK_RETURN = 0x0D,
        VK_SHIFT = 0x10,
        VK_CONTROL = 0x11,
        VK_MENU = 0x12,
        VK_PAUSE = 0x13,
        VK_CAPITAL = 0x14,
        VK_ESCAPE = 0x1B,
        VK_SPACE = 0x20,
        VK_PRIOR = 0x21,
        VK_NEXT = 0x22,
        VK_END = 0x23,
        VK_HOME = 0x24,
        VK_LEFT = 0x25,
        VK_UP = 0x26,
        VK_RIGHT = 0x27,
        VK_DOWN = 0x28,
        VK_SELECT = 0x29,
        VK_PRINT = 0x2A,
        VK_EXECUTE = 0x2B,
        VK_SNAPSHOT = 0x2C,
        VK_INSERT = 0x2D,
        VK_DELETE = 0x2E,
        VK_HELP = 0x2F,
        VK_0 = 0x30,
        VK_1 = 0x31,
        VK_2 = 0x32,
        VK_3 = 0x33,
        VK_4 = 0x34,
        VK_5 = 0x35,
        VK_6 = 0x36,
        VK_7 = 0x37,
        VK_8 = 0x38,
        VK_9 = 0x39,
        VK_A = 0x41,
        VK_B = 0x42,
        VK_C = 0x43,
        VK_D = 0x44,
        VK_E = 0x45,
        VK_F = 0x46,
        VK_G = 0x47,
        VK_H = 0x48,
        VK_I = 0x49,
        VK_J = 0x4A,
        VK_K = 0x4B,
        VK_L = 0x4C,
        VK_M = 0x4D,
        VK_N = 0x4E,
        VK_O = 0x4F,
        VK_P = 0x50,
        VK_Q = 0x51,
        VK_R = 0x52,
        VK_S = 0x53,
        VK_T = 0x54,
        VK_U = 0x55,
        VK_V = 0x56,
        VK_W = 0x57,
        VK_X = 0x58,
        VK_Y = 0x59,
        VK_Z = 0x5A,
        VK_LWIN = 0x5B,
        VK_RWIN = 0x5C,
        VK_APPS = 0x5D,
        VK_SLEEP = 0x5F,
        VK_NUMPAD0 = 0x60,
        VK_NUMPAD1 = 0x61,
        VK_NUMPAD2 = 0x62,
        VK_NUMPAD3 = 0x63,
        VK_NUMPAD4 = 0x64,
        VK_NUMPAD5 = 0x65,
        VK_NUMPAD6 = 0x66,
        VK_NUMPAD7 = 0x67,
        VK_NUMPAD8 = 0x68,
        VK_NUMPAD9 = 0x69,
        VK_MULTIPLY = 0x6A,
        VK_ADD = 0x6B,
        VK_SEPARATOR = 0x6C,
        VK_SUBTRACT = 0x6D,
        VK_DECIMAL = 0x6E,
        VK_DIVIDE = 0x6F,
        VK_F1 = 0x70,
        VK_F2 = 0x71,
        VK_F3 = 0x72,
        VK_F4 = 0x73,
        VK_F5 = 0x74,
        VK_F6 = 0x75,
        VK_F7 = 0x76,
        VK_F8 = 0x77,
        VK_F9 = 0x78,
        VK_F10 = 0x79,
        VK_F11 = 0x7A,
        VK_F12 = 0x7B,
        VK_F13 = 0x7C,
        VK_F14 = 0x7D,
        VK_F15 = 0x7E,
        VK_F16 = 0x7F,
        VK_F17 = 0x80,
        VK_F18 = 0x81,
        VK_F19 = 0x82,
        VK_F20 = 0x83,
        VK_F21 = 0x84,
        VK_F22 = 0x85,
        VK_F23 = 0x86,
        VK_F24 = 0x87,
        VK_NUMLOCK = 0x90,
        VK_SCROLL = 0x91,
        VK_LSHIFT = 0xA0,
        VK_RSHIFT = 0xA1,
        VK_LCONTROL = 0xA2,
        VK_RCONTROL = 0xA3,
        VK_LMENU = 0xA4,
        VK_RMENU = 0xA5,
        VK_OEM_1 = 0xBA,
        VK_OEM_PLUS = 0xBB,
        VK_OEM_COMMA = 0xBC,
        VK_OEM_MINUS = 0xBD,
        VK_OEM_PERIOD = 0xBE,
        VK_OEM_2 = 0xBF,
        VK_OEM_3 = 0xC0,
        VK_OEM_4 = 0xDB,
        VK_OEM_5 = 0xDC,
        VK_OEM_6 = 0xDD,
        VK_OEM_7 = 0xDE,
        VK_OEM_8 = 0xDF,
        VK_OEM_102 = 0xE2,
        VK_NONAME = 0xFC,
    }

    public enum WindowMessage : uint
    {
        WM_NULL = 0x0000,
        WM_ACTIVATE = 0x0006,
        WM_SETFOCUS = 0x0007,
        WM_KILLFOCUS = 0x0008,
        WM_CLOSE = 0x0010,
        WM_KEYDOWN = 0x0100,
        WM_KEYUP = 0x0101,
        WM_CHAR = 0x0102,
        WM_SYSKEYDOWN = 0x0104,
        WM_SYSKEYUP = 0x0105,
        WM_SYSCOMMAND = 0x0112,
        WM_MOUSEMOVE = 0x0200,
        WM_LBUTTONDOWN = 0x0201,
        WM_LBUTTONUP = 0x0202,
        WM_RBUTTONDOWN = 0x0204,
        WM_RBUTTONUP = 0x0205,
        WM_MBUTTONDOWN = 0x0207,
        WM_MBUTTONUP = 0x0208,
        WM_MOUSEWHEEL = 0x020A,
    }

    [Flags]
    public enum MOUSEEVENTF : uint
    {
        MOUSEEVENTF_MOVE = 0x0001,
        MOUSEEVENTF_LEFTDOWN = 0x0002,
        MOUSEEVENTF_LEFTUP = 0x0004,
        MOUSEEVENTF_RIGHTDOWN = 0x0008,
        MOUSEEVENTF_RIGHTUP = 0x0010,
        MOUSEEVENTF_MIDDLEDOWN = 0x0020,
        MOUSEEVENTF_MIDDLEUP = 0x0040,
        MOUSEEVENTF_XDOWN = 0x0080,
        MOUSEEVENTF_XUP = 0x0100,
        MOUSEEVENTF_WHEEL = 0x0800,
        MOUSEEVENTF_ABSOLUTE = 0x8000,
    }

    public enum ShowWindowCommand : int
    {
        SW_HIDE = 0,
        SW_SHOWNORMAL = 1,
        SW_SHOWMINIMIZED = 2,
        SW_SHOWMAXIMIZED = 3,
        SW_SHOWNOACTIVATE = 4,
        SW_SHOW = 5,
        SW_MINIMIZE = 6,
        SW_SHOWMINNOACTIVE = 7,
        SW_SHOWNA = 8,
        SW_RESTORE = 9,
    }

    public enum SysCommand : uint
    {
        SC_RESTORE = 0xF120,
        SC_MINIMIZE = 0xF020,
        SC_MAXIMIZE = 0xF030,
        SC_CLOSE = 0xF060,
    }

    public static short GetAsyncKeyState(int vKey) => GetAsyncKeyState((VK)vKey);

    public static short GetAsyncKeyState(VK vKey)
    {
        if (MacKeyMap.IsMouseVk(vKey, out int btn))
        {
            return MacNative.bgi_mac_is_mouse_button_down(btn) != 0 ? unchecked((short)0x8000) : (short)0;
        }
        if (MacKeyMap.TryToMacKeyCode(vKey, out ushort code))
        {
            return MacNative.bgi_mac_is_key_down(code) != 0 ? unchecked((short)0x8000) : (short)0;
        }
        return 0;
    }

    public static short GetKeyState(int vKey) => GetAsyncKeyState(vKey);

    public static void mouse_event(MOUSEEVENTF dwFlags, int dx, int dy, int dwData = 0, nint dwExtraInfo = 0)
    {
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_MOVE) != 0)
        {
            MacNative.bgi_mac_mouse_move_relative(dx, dy, 0, 0);
        }
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_LEFTDOWN) != 0)
            MacNative.bgi_mac_mouse_button(-2e6, -2e6, 0, 1, 1);
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_LEFTUP) != 0)
            MacNative.bgi_mac_mouse_button(-2e6, -2e6, 0, 0, 1);
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_RIGHTDOWN) != 0)
            MacNative.bgi_mac_mouse_button(-2e6, -2e6, 1, 1, 1);
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_RIGHTUP) != 0)
            MacNative.bgi_mac_mouse_button(-2e6, -2e6, 1, 0, 1);
        if ((dwFlags & MOUSEEVENTF.MOUSEEVENTF_WHEEL) != 0)
            MacNative.bgi_mac_mouse_scroll(dwData / 120, 0);
    }

    public static bool PostMessage(HWND hWnd, uint msg, nint wParam = 0, nint lParam = 0)
    {
        var wm = (WindowMessage)msg;
        switch (wm)
        {
            case WindowMessage.WM_KEYDOWN:
            case WindowMessage.WM_SYSKEYDOWN:
                if (MacKeyMap.TryToMacKeyCode((VK)(int)wParam, out ushort kcDown))
                    MacNative.bgi_mac_key_event(kcDown, 1, 0);
                return true;
            case WindowMessage.WM_KEYUP:
            case WindowMessage.WM_SYSKEYUP:
                if (MacKeyMap.TryToMacKeyCode((VK)(int)wParam, out ushort kcUp))
                    MacNative.bgi_mac_key_event(kcUp, 0, 0);
                return true;
            case WindowMessage.WM_LBUTTONDOWN:
                MacNative.bgi_mac_mouse_button(-2e6, -2e6, 0, 1, 1);
                return true;
            case WindowMessage.WM_LBUTTONUP:
                MacNative.bgi_mac_mouse_button(-2e6, -2e6, 0, 0, 1);
                return true;
            case WindowMessage.WM_RBUTTONDOWN:
                MacNative.bgi_mac_mouse_button(-2e6, -2e6, 1, 1, 1);
                return true;
            case WindowMessage.WM_RBUTTONUP:
                MacNative.bgi_mac_mouse_button(-2e6, -2e6, 1, 0, 1);
                return true;
            default:
                return true;
        }
    }

    public static bool PostMessage(HWND hWnd, WindowMessage msg, nint wParam = 0, nint lParam = 0)
        => PostMessage(hWnd, (uint)msg, wParam, lParam);

    public static nint SendMessage(HWND hWnd, uint msg, nint wParam = 0, nint lParam = 0)
    {
        PostMessage(hWnd, msg, wParam, lParam);
        return 0;
    }

    public static nint SendMessage(HWND hWnd, WindowMessage msg, nint wParam = 0, nint lParam = 0)
        => SendMessage(hWnd, (uint)msg, wParam, lParam);

    public static bool SetForegroundWindow(HWND hWnd) => MacNative.bgi_mac_activate_window((uint)(nint)hWnd) != 0;
    public static bool ShowWindow(HWND hWnd, ShowWindowCommand nCmdShow) => MacNative.bgi_mac_activate_window((uint)(nint)hWnd) != 0;
    public static bool BringWindowToTop(HWND hWnd) => MacNative.bgi_mac_activate_window((uint)(nint)hWnd) != 0;
    public static HWND SetActiveWindow(HWND hWnd) { MacNative.bgi_mac_activate_window((uint)(nint)hWnd); return hWnd; }
    public static bool IsWindow(HWND hWnd) => MacNative.bgi_mac_is_window_alive((uint)(nint)hWnd) != 0;
    public static bool IsIconic(HWND hWnd) => MacNative.bgi_mac_is_window_minimized((uint)(nint)hWnd) != 0;
    public static HWND GetForegroundWindow() => HWND.NULL;
    public static HWND FindWindow(string? lpClassName, string? lpWindowName) => HWND.NULL;

    public static bool GetCursorPos(out POINT lpPoint)
    {
        MacNative.bgi_mac_get_mouse_position(out double x, out double y);
        MacNative.bgi_mac_get_main_screen_info(out _, out _, out double scale);
        lpPoint = new POINT((int)Math.Round(x * scale), (int)Math.Round(y * scale));
        return true;
    }

    public static bool SetCursorPos(int X, int Y)
    {
        MacNative.bgi_mac_get_main_screen_info(out _, out _, out double scale);
        if (scale <= 0) scale = 1.0;
        MacNative.bgi_mac_mouse_move(X / scale, Y / scale);
        return true;
    }

    public static bool GetWindowRect(HWND hWnd, out RECT lpRect)
    {
        if (MacNative.bgi_mac_get_window_info((uint)(nint)hWnd, out var info) != 0)
        {
            double s = info.BackingScale > 0 ? info.BackingScale : 1.0;
            int l = (int)Math.Round(info.X * s);
            int t = (int)Math.Round((info.Y + info.ContentOffsetY) * s);
            int w = (int)Math.Round(info.Width * s);
            int h = (int)Math.Round(Math.Max(1.0, info.Height - info.ContentOffsetY) * s);
            lpRect = new RECT(l, t, l + w, t + h);
            return true;
        }
        lpRect = default;
        return false;
    }

    public static bool GetClientRect(HWND hWnd, out RECT lpRect)
    {
        if (GetWindowRect(hWnd, out var wr))
        {
            lpRect = new RECT(0, 0, wr.Width, wr.Height);
            return true;
        }
        lpRect = default;
        return false;
    }

    public static bool ClientToScreen(HWND hWnd, ref POINT lpPoint)
    {
        if (GetWindowRect(hWnd, out var wr))
        {
            lpPoint.X += wr.Left;
            lpPoint.Y += wr.Top;
            return true;
        }
        return false;
    }

    public static uint GetWindowThreadProcessId(HWND hWnd, out uint lpdwProcessId)
    {
        if (MacNative.bgi_mac_get_window_info((uint)(nint)hWnd, out var info) != 0)
        {
            lpdwProcessId = (uint)info.Pid;
            return (uint)info.Pid;
        }
        lpdwProcessId = 0;
        return 0;
    }

    public static int GetWindowText(HWND hWnd, StringBuilder lpString, int nMaxCount)
    {
        if (MacNative.bgi_mac_get_window_info((uint)(nint)hWnd, out var info) != 0)
        {
            lpString.Append(info.WindowTitle);
            return lpString.Length;
        }
        return 0;
    }

    public static uint MapVirtualKey(uint uCode, uint uMapType) => uCode;

    public delegate bool EnumWindowsProc(HWND hwnd, nint lParam);
    public static bool EnumWindows(EnumWindowsProc lpEnumFunc, nint lParam) => true;

    public enum GetWindowCmd : uint
    {
        GW_HWNDFIRST = 0,
        GW_HWNDLAST = 1,
        GW_HWNDNEXT = 2,
        GW_HWNDPREV = 3,
        GW_OWNER = 4,
        GW_CHILD = 5,
        GW_ENABLEDPOPUP = 6,
    }

    public static int GetWindowTextLength(HWND hWnd) => 0;
    public static HWND GetWindow(HWND hWnd, GetWindowCmd uCmd) => HWND.NULL;
    public static bool IsWindowVisible(HWND hWnd) => true;
    public static bool IsWindowEnabled(HWND hWnd) => true;
}

public readonly struct ACCESS_MASK
{
    public uint Value { get; }
    public ACCESS_MASK(uint value) => Value = value;
    public ACCESS_MASK(Kernel32.ProcessAccess value) => Value = (uint)value;
    public static implicit operator ACCESS_MASK(uint v) => new(v);
    public static implicit operator ACCESS_MASK(Kernel32.ProcessAccess v) => new((uint)v);
}

public static class Kernel32
{
    [Flags]
    public enum EXECUTION_STATE : uint
    {
        ES_AWAYMODE_REQUIRED = 0x00000040,
        ES_CONTINUOUS = 0x80000000,
        ES_DISPLAY_REQUIRED = 0x00000002,
        ES_SYSTEM_REQUIRED = 0x00000001,
    }

    [Flags]
    public enum ProcessAccess : uint
    {
        PROCESS_QUERY_INFORMATION = 0x0400,
        PROCESS_QUERY_LIMITED_INFORMATION = 0x1000,
        PROCESS_VM_READ = 0x0010,
        PROCESS_TERMINATE = 0x0001,
    }

    public sealed class SafeHPROCESS : IDisposable
    {
        public bool IsInvalid => true;
        public void Dispose() { }
    }

    public static EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags) => esFlags;
    public static SafeHPROCESS OpenProcess(ACCESS_MASK dwDesiredAccess, bool bInheritHandle, uint dwProcessId) => new();
    public static bool QueryFullProcessImageName(SafeHPROCESS hProcess, uint dwFlags, StringBuilder lpExeName, ref uint lpdwSize) => false;
}

public static class Gdi32
{
    public static uint GetPixel(nint hdc, int x, int y) => 0;
    public static bool DeleteDC(nint hdc) => true;
}

public static class SHCore
{
    public enum MONITOR_DPI_TYPE { MDT_EFFECTIVE_DPI = 0 }
}
