using System.Collections.Generic;
using Vanara.PInvoke;

namespace BetterGenshinImpact.Mac.Platform;

/// <summary>
/// Maps Windows Virtual-Key codes (User32.VK) to macOS Carbon/Quartz virtual key codes (CGKeyCode)
/// and vice versa.
/// </summary>
public static class MacKeyMap
{
    private static readonly Dictionary<User32.VK, ushort> VkToMac = new()
    {
        // Letters
        [User32.VK.VK_A] = 0x00,
        [User32.VK.VK_S] = 0x01,
        [User32.VK.VK_D] = 0x02,
        [User32.VK.VK_F] = 0x03,
        [User32.VK.VK_H] = 0x04,
        [User32.VK.VK_G] = 0x05,
        [User32.VK.VK_Z] = 0x06,
        [User32.VK.VK_X] = 0x07,
        [User32.VK.VK_C] = 0x08,
        [User32.VK.VK_V] = 0x09,
        [User32.VK.VK_B] = 0x0B,
        [User32.VK.VK_Q] = 0x0C,
        [User32.VK.VK_W] = 0x0D,
        [User32.VK.VK_E] = 0x0E,
        [User32.VK.VK_R] = 0x0F,
        [User32.VK.VK_Y] = 0x10,
        [User32.VK.VK_T] = 0x11,
        [User32.VK.VK_1] = 0x12,
        [User32.VK.VK_2] = 0x13,
        [User32.VK.VK_3] = 0x14,
        [User32.VK.VK_4] = 0x15,
        [User32.VK.VK_6] = 0x16,
        [User32.VK.VK_5] = 0x17,
        [User32.VK.VK_OEM_PLUS] = 0x18,
        [User32.VK.VK_9] = 0x19,
        [User32.VK.VK_7] = 0x1A,
        [User32.VK.VK_OEM_MINUS] = 0x1B,
        [User32.VK.VK_8] = 0x1C,
        [User32.VK.VK_0] = 0x1D,
        [User32.VK.VK_OEM_6] = 0x1E, // ]
        [User32.VK.VK_O] = 0x1F,
        [User32.VK.VK_U] = 0x20,
        [User32.VK.VK_OEM_4] = 0x21, // [
        [User32.VK.VK_I] = 0x22,
        [User32.VK.VK_P] = 0x23,
        [User32.VK.VK_RETURN] = 0x24,
        [User32.VK.VK_L] = 0x25,
        [User32.VK.VK_J] = 0x26,
        [User32.VK.VK_OEM_7] = 0x27, // '
        [User32.VK.VK_K] = 0x28,
        [User32.VK.VK_OEM_1] = 0x29, // ;
        [User32.VK.VK_OEM_5] = 0x2A, // \
        [User32.VK.VK_OEM_COMMA] = 0x2B,
        [User32.VK.VK_OEM_2] = 0x2C, // /
        [User32.VK.VK_N] = 0x2D,
        [User32.VK.VK_M] = 0x2E,
        [User32.VK.VK_OEM_PERIOD] = 0x2F,
        [User32.VK.VK_TAB] = 0x30,
        [User32.VK.VK_SPACE] = 0x31,
        [User32.VK.VK_OEM_3] = 0x32, // `
        [User32.VK.VK_BACK] = 0x33,
        [User32.VK.VK_ESCAPE] = 0x35,

        // Modifiers
        [User32.VK.VK_LWIN] = 0x37,
        [User32.VK.VK_RWIN] = 0x36,
        [User32.VK.VK_SHIFT] = 0x38,
        [User32.VK.VK_LSHIFT] = 0x38,
        [User32.VK.VK_RSHIFT] = 0x3C,
        [User32.VK.VK_CAPITAL] = 0x39,
        [User32.VK.VK_MENU] = 0x3A,
        [User32.VK.VK_LMENU] = 0x3A,
        [User32.VK.VK_RMENU] = 0x3D,
        [User32.VK.VK_CONTROL] = 0x3B,
        [User32.VK.VK_LCONTROL] = 0x3B,
        [User32.VK.VK_RCONTROL] = 0x3E,

        // Function keys
        [User32.VK.VK_F1] = 0x7A,
        [User32.VK.VK_F2] = 0x78,
        [User32.VK.VK_F3] = 0x63,
        [User32.VK.VK_F4] = 0x76,
        [User32.VK.VK_F5] = 0x60,
        [User32.VK.VK_F6] = 0x61,
        [User32.VK.VK_F7] = 0x62,
        [User32.VK.VK_F8] = 0x64,
        [User32.VK.VK_F9] = 0x65,
        [User32.VK.VK_F10] = 0x6D,
        [User32.VK.VK_F11] = 0x67,
        [User32.VK.VK_F12] = 0x6F,

        // Navigation
        [User32.VK.VK_HOME] = 0x73,
        [User32.VK.VK_PRIOR] = 0x74, // Page Up
        [User32.VK.VK_DELETE] = 0x75,
        [User32.VK.VK_END] = 0x77,
        [User32.VK.VK_NEXT] = 0x79, // Page Down
        [User32.VK.VK_LEFT] = 0x7B,
        [User32.VK.VK_RIGHT] = 0x7C,
        [User32.VK.VK_DOWN] = 0x7D,
        [User32.VK.VK_UP] = 0x7E,

        // Numpad
        [User32.VK.VK_NUMPAD0] = 0x52,
        [User32.VK.VK_NUMPAD1] = 0x53,
        [User32.VK.VK_NUMPAD2] = 0x54,
        [User32.VK.VK_NUMPAD3] = 0x55,
        [User32.VK.VK_NUMPAD4] = 0x56,
        [User32.VK.VK_NUMPAD5] = 0x57,
        [User32.VK.VK_NUMPAD6] = 0x58,
        [User32.VK.VK_NUMPAD7] = 0x59,
        [User32.VK.VK_NUMPAD8] = 0x5B,
        [User32.VK.VK_NUMPAD9] = 0x5C,
        [User32.VK.VK_DECIMAL] = 0x41,
        [User32.VK.VK_MULTIPLY] = 0x43,
        [User32.VK.VK_ADD] = 0x45,
        [User32.VK.VK_DIVIDE] = 0x4B,
        [User32.VK.VK_SUBTRACT] = 0x4E,
    };

    private static readonly Dictionary<ushort, User32.VK> MacToVk = BuildReverse();

    private static Dictionary<ushort, User32.VK> BuildReverse()
    {
        var rev = new Dictionary<ushort, User32.VK>();
        foreach (var (vk, mac) in VkToMac)
        {
            rev.TryAdd(mac, vk);
        }
        return rev;
    }

    public static bool TryToMacKeyCode(User32.VK vk, out ushort keyCode) => VkToMac.TryGetValue(vk, out keyCode);

    public static bool TryToVk(ushort macKeyCode, out User32.VK vk) => MacToVk.TryGetValue(macKeyCode, out vk);

    public static bool IsMouseVk(User32.VK vk, out int mouseButton)
    {
        switch (vk)
        {
            case User32.VK.VK_LBUTTON: mouseButton = 0; return true;
            case User32.VK.VK_RBUTTON: mouseButton = 1; return true;
            case User32.VK.VK_MBUTTON: mouseButton = 2; return true;
            case User32.VK.VK_XBUTTON1: mouseButton = 3; return true;
            case User32.VK.VK_XBUTTON2: mouseButton = 4; return true;
            default: mouseButton = -1; return false;
        }
    }
}
