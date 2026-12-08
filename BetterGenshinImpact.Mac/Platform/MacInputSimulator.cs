using System;
using System.Collections.Generic;
using System.Threading;
using BetterGenshinImpact.Core.Input;
using BetterGenshinImpact.Mac.Platform;
using Vanara.PInvoke;

namespace Fischless.WindowsInput;

/// <summary>
/// macOS CGEvent-backed implementation of Fischless.WindowsInput.InputSimulator
/// so any legacy Simulation.SendInput calls automatically work on PlayCover macOS.
/// </summary>
public sealed class InputSimulator : IInputSimulator
{
    private readonly MacInputBackend _backend = new(0);

    public IKeyboardSimulator Keyboard { get; }
    public IMouseSimulator Mouse { get; }
    public IInputDeviceStateAdaptor InputDeviceState { get; }

    public InputSimulator()
    {
        Keyboard = new MacKeyboardSimulator(_backend.Foreground);
        Mouse = new MacMouseSimulator(_backend.Foreground);
        InputDeviceState = new MacDeviceStateAdaptor();
    }

    private sealed class MacKeyboardSimulator(IInputChannel ch) : IKeyboardSimulator
    {
        public IMouseSimulator Mouse => new MacMouseSimulator(ch);

        public IKeyboardSimulator KeyDown(User32.VK keyCode) { ch.Keyboard.KeyDown(keyCode); return this; }
        public IKeyboardSimulator KeyDown(bool? isExtendedKey, User32.VK keyCode) { ch.Keyboard.KeyDown(keyCode); return this; }
        public IKeyboardSimulator KeyDown(params User32.VK[] keyCodes) { foreach (var k in keyCodes) ch.Keyboard.KeyDown(k); return this; }
        public IKeyboardSimulator KeyPress(User32.VK keyCode) { ch.Keyboard.KeyPress(keyCode); return this; }
        public IKeyboardSimulator KeyPress(bool? isExtendedKey, User32.VK keyCode) { ch.Keyboard.KeyPress(keyCode); return this; }
        public IKeyboardSimulator KeyPress(params User32.VK[] keyCodes) { foreach (var k in keyCodes) ch.Keyboard.KeyPress(k); return this; }
        public IKeyboardSimulator KeyPress(bool? isExtendedKey, params User32.VK[] keyCodes) { foreach (var k in keyCodes) ch.Keyboard.KeyPress(k); return this; }
        public IKeyboardSimulator KeyUp(User32.VK keyCode) { ch.Keyboard.KeyUp(keyCode); return this; }
        public IKeyboardSimulator KeyUp(bool? isExtendedKey, User32.VK keyCode) { ch.Keyboard.KeyUp(keyCode); return this; }
        public IKeyboardSimulator KeyUp(params User32.VK[] keyCodes) { foreach (var k in keyCodes) ch.Keyboard.KeyUp(k); return this; }
        public IKeyboardSimulator ModifiedKeyStroke(IEnumerable<User32.VK> modifierKeyCodes, IEnumerable<User32.VK> keyCodes)
        {
            foreach (var m in modifierKeyCodes) ch.Keyboard.KeyDown(m);
            foreach (var k in keyCodes) ch.Keyboard.KeyPress(k);
            foreach (var m in modifierKeyCodes) ch.Keyboard.KeyUp(m);
            return this;
        }
        public IKeyboardSimulator ModifiedKeyStroke(IEnumerable<User32.VK> modifierKeyCodes, User32.VK keyCode)
            => ModifiedKeyStroke(modifierKeyCodes, [keyCode]);
        public IKeyboardSimulator ModifiedKeyStroke(User32.VK modifierKey, IEnumerable<User32.VK> keyCodes)
            => ModifiedKeyStroke([modifierKey], keyCodes);
        public IKeyboardSimulator ModifiedKeyStroke(User32.VK modifierKeyCode, User32.VK keyCode)
            => ModifiedKeyStroke([modifierKeyCode], [keyCode]);
        public IKeyboardSimulator TextEntry(string text) => this;
        public IKeyboardSimulator TextEntry(char character) => this;
        public IKeyboardSimulator Sleep(int millsecondsTimeout) { Thread.Sleep(millsecondsTimeout); return this; }
        public IKeyboardSimulator Sleep(TimeSpan timeout) { Thread.Sleep(timeout); return this; }
    }

    private sealed class MacMouseSimulator(IInputChannel ch) : IMouseSimulator
    {
        public IKeyboardSimulator Keyboard => new MacKeyboardSimulator(ch);

        public IMouseSimulator MoveMouseBy(int pixelDeltaX, int pixelDeltaY) { ch.Mouse.MoveMouseBy(pixelDeltaX, pixelDeltaY); return this; }
        public IMouseSimulator MoveMouseTo(double absoluteX, double absoluteY) { ch.Mouse.MoveMouseTo(absoluteX, absoluteY); return this; }
        public IMouseSimulator MoveMouseToPositionOnVirtualDesktop(double absoluteX, double absoluteY) { ch.Mouse.MoveMouseTo(absoluteX, absoluteY); return this; }
        public IMouseSimulator LeftButtonDown() { ch.Mouse.LeftButtonDown(); return this; }
        public IMouseSimulator LeftButtonUp() { ch.Mouse.LeftButtonUp(); return this; }
        public IMouseSimulator LeftButtonClick() { ch.Mouse.LeftButtonClick(); return this; }
        public IMouseSimulator LeftButtonDoubleClick() { ch.Mouse.LeftButtonClick(); Thread.Sleep(40); ch.Mouse.LeftButtonClick(); return this; }
        public IMouseSimulator RightButtonDown() { ch.Mouse.RightButtonDown(); return this; }
        public IMouseSimulator RightButtonUp() { ch.Mouse.RightButtonUp(); return this; }
        public IMouseSimulator RightButtonClick() { ch.Mouse.RightButtonClick(); return this; }
        public IMouseSimulator RightButtonDoubleClick() { ch.Mouse.RightButtonClick(); Thread.Sleep(40); ch.Mouse.RightButtonClick(); return this; }
        public IMouseSimulator MiddleButtonDown() { ch.Mouse.MiddleButtonDown(); return this; }
        public IMouseSimulator MiddleButtonUp() { ch.Mouse.MiddleButtonUp(); return this; }
        public IMouseSimulator MiddleButtonClick() { ch.Mouse.MiddleButtonClick(); return this; }
        public IMouseSimulator MiddleButtonDoubleClick() { ch.Mouse.MiddleButtonClick(); Thread.Sleep(40); ch.Mouse.MiddleButtonClick(); return this; }
        public IMouseSimulator XButtonDown(int buttonId) { ch.Mouse.XButtonDown(buttonId); return this; }
        public IMouseSimulator XButtonUp(int buttonId) { ch.Mouse.XButtonUp(buttonId); return this; }
        public IMouseSimulator XButtonClick(int buttonId) { ch.Mouse.XButtonClick(buttonId); return this; }
        public IMouseSimulator XButtonDoubleClick(int buttonId) { ch.Mouse.XButtonClick(buttonId); Thread.Sleep(40); ch.Mouse.XButtonClick(buttonId); return this; }
        public IMouseSimulator VerticalScroll(int scrollAmountInClicks) { ch.Mouse.VerticalScroll(scrollAmountInClicks); return this; }
        public IMouseSimulator HorizontalScroll(int scrollAmountInClicks) { MacNative.bgi_mac_mouse_scroll(0, scrollAmountInClicks); return this; }
        public IMouseSimulator Sleep(int millsecondsTimeout) { Thread.Sleep(millsecondsTimeout); return this; }
        public IMouseSimulator Sleep(TimeSpan timeout) { Thread.Sleep(timeout); return this; }
    }

    private sealed class MacDeviceStateAdaptor : IInputDeviceStateAdaptor
    {
        public bool IsKeyDown(User32.VK keyCode) => (User32.GetAsyncKeyState(keyCode) & 0x8000) != 0;
        public bool IsKeyUp(User32.VK keyCode) => !IsKeyDown(keyCode);
        public bool IsHardwareKeyDown(User32.VK keyCode) => IsKeyDown(keyCode);
        public bool IsHardwareKeyUp(User32.VK keyCode) => !IsKeyDown(keyCode);
        public bool IsTogglingKeyInEffect(User32.VK keyCode) => false;
    }
}
