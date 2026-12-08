using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace BetterGenshinImpact.Service.Notification
{
    public sealed class NotificationBuilder
    {
        public object? Screenshot { get; set; }
        public NotificationEventResult Result { get; set; }
        public string? MessageText { get; set; }

        public NotificationBuilder Summary(string? text) => this;
        public NotificationBuilder Message(string? text) { MessageText = text; return this; }
        public NotificationBuilder Data(object? data) => this;
        public NotificationBuilder WithScreenshot(object? mat) { Screenshot = mat; return this; }
        public void Send(string? message = null) { }
        public void Success(string? message = null) { }
        public void Error(string? message = null, Exception? ex = null) { }
        public void Fail(string? message = null, Exception? ex = null) { }
        public void Warning(string? message = null) { }
        public Task SendAsync(string? message = null) => Task.CompletedTask;
    }

    public enum NotificationEventResult
    {
        Success,
        PartialSuccess,
        Fail,
        Warning,
    }

    public static class Notify
    {
        public static NotificationBuilder Event(object? eventType) => new();
    }

    public class NotificationConfig : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public bool IncludeScreenShot { get; set; }
        public bool WebhookEnabled { get; set; }
        public string WebhookEndpoint { get; set; } = string.Empty;
        public bool DragonEndSummaryEnabled { get; set; }
        public bool JsNotificationEnabled { get; set; }
    }
}

namespace BetterGenshinImpact.Service.Notification.Model.Enum
{
    public sealed class NotificationEvent
    {
        public static readonly NotificationEvent DomainStart = new();
        public static readonly NotificationEvent DomainEnd = new();
        public static readonly NotificationEvent DomainReward = new();
        public static readonly NotificationEvent DomainRetry = new();
        public static readonly NotificationEvent TaskCancel = new();
        public static readonly NotificationEvent TaskError = new();
        public static readonly NotificationEvent GroupStart = new();
        public static readonly NotificationEvent GroupEnd = new();
        public static readonly NotificationEvent DragonStart = new();
        public static readonly NotificationEvent DragonEnd = new();
        public static readonly NotificationEvent TcgStart = new();
        public static readonly NotificationEvent TcgEnd = new();
        public static readonly NotificationEvent AlbumStart = new();
        public static readonly NotificationEvent AlbumEnd = new();
        public static readonly NotificationEvent AlbumError = new();
        public static readonly NotificationEvent DailyReward = new();
        public static readonly NotificationEvent JsStart = new();
        public static readonly NotificationEvent JsEnd = new();
        public static readonly NotificationEvent JsError = new();
        public static readonly NotificationEvent JsCustom = new();
        public static readonly NotificationEvent AutoFishingStart = new();
        public static readonly NotificationEvent AutoFishingEnd = new();
        public static readonly NotificationEvent AutoWoodStart = new();
        public static readonly NotificationEvent AutoWoodEnd = new();
        public static readonly NotificationEvent AutoFightStart = new();
        public static readonly NotificationEvent AutoFightEnd = new();
        public static readonly NotificationEvent AutoPathingStart = new();
        public static readonly NotificationEvent AutoPathingEnd = new();
        public static readonly NotificationEvent AutoLeyLineOutcropStart = new();
        public static readonly NotificationEvent AutoLeyLineOutcropEnd = new();
        public static readonly NotificationEvent LeyLineStart = new();
        public static readonly NotificationEvent LeyLineEnd = new();
        public static readonly NotificationEvent LeyLineInfo = new();
        public static readonly NotificationEvent AutoBossStart = new();
        public static readonly NotificationEvent AutoBossEnd = new();
        public static readonly NotificationEvent AutoStygianOnslaughtStart = new();
        public static readonly NotificationEvent AutoStygianOnslaughtEnd = new();
        public static readonly NotificationEvent AutoArtifactSalvageStart = new();
        public static readonly NotificationEvent AutoArtifactSalvageEnd = new();
        public static readonly NotificationEvent Test = new();
    }
}

namespace System.Windows.Forms
{
    [Flags]
    public enum MouseButtons
    {
        None = 0,
        Left = 1048576,
        Right = 2097152,
        Middle = 4194304,
        XButton1 = 8388608,
        XButton2 = 16777216,
    }

    [Flags]
    public enum Keys
    {
        None = 0,
        LButton = 1, RButton = 2, MButton = 4, XButton1 = 5, XButton2 = 6,
        Back = 8, Tab = 9, Return = 13, Enter = 13,
        ShiftKey = 16, ControlKey = 17, Menu = 18, Pause = 19, Capital = 20, Escape = 27, Space = 32,
        PageUp = 33, PageDown = 34, End = 35, Home = 36, Left = 37, Up = 38, Right = 39, Down = 40,
        Insert = 45, Delete = 46,
        D0 = 48, D1 = 49, D2 = 50, D3 = 51, D4 = 52, D5 = 53, D6 = 54, D7 = 55, D8 = 56, D9 = 57,
        A = 65, B = 66, C = 67, D = 68, E = 69, F = 70, G = 71, H = 72, I = 73, J = 74, K = 75, L = 76, M = 77,
        N = 78, O = 79, P = 80, Q = 81, R = 82, S = 83, T = 84, U = 85, V = 86, W = 87, X = 88, Y = 89, Z = 90,
        F1 = 112, F2 = 113, F3 = 114, F4 = 115, F5 = 116, F6 = 117, F7 = 118, F8 = 119, F9 = 120, F10 = 121, F11 = 122, F12 = 123,
        LShiftKey = 160, RShiftKey = 161, LControlKey = 162, RControlKey = 163, LMenu = 164, RMenu = 165,
        Oem1 = 186, Oemplus = 187, Oemcomma = 188, OemMinus = 189, OemPeriod = 190, Oem2 = 191, Oemtilde = 192,
        OemOpenBrackets = 219, Oem5 = 220, Oem6 = 221, Oem7 = 222,
        Shift = 65536, Control = 131072, Alt = 262144,
    }
}

namespace System.Windows.Media
{
    public abstract class ImageSource { }
    public class BitmapSource : ImageSource { }
    public class BitmapImage : BitmapSource
    {
        public Uri? UriSource { get; set; }
        public BitmapImage() { }
        public BitmapImage(Uri uri) => UriSource = uri;
    }
}

namespace System.Windows.Input
{
    public enum Key
    {
        None = 0, Cancel = 1, Back = 2, Tab = 3, LineFeed = 4, Clear = 5, Return = 6, Enter = 6,
        Pause = 7, Capital = 8, CapsLock = 8, Escape = 13, Space = 18, Prior = 19, PageUp = 19,
        Next = 20, PageDown = 20, End = 21, Home = 22, Left = 23, Up = 24, Right = 25, Down = 26,
        Select = 27, Print = 28, Execute = 29, Snapshot = 30, PrintScreen = 30, Insert = 31, Delete = 32, Help = 33,
        D0 = 34, D1 = 35, D2 = 36, D3 = 37, D4 = 38, D5 = 39, D6 = 40, D7 = 41, D8 = 42, D9 = 43,
        A = 44, B = 45, C = 46, D = 47, E = 48, F = 49, G = 50, H = 51, I = 52, J = 53, K = 54, L = 55, M = 56,
        N = 57, O = 58, P = 59, Q = 60, R = 61, S = 62, T = 63, U = 64, V = 65, W = 66, X = 67, Y = 68, Z = 69,
        LWin = 70, RWin = 71, Apps = 72, Sleep = 73,
        NumPad0 = 74, NumPad1 = 75, NumPad2 = 76, NumPad3 = 77, NumPad4 = 78,
        NumPad5 = 79, NumPad6 = 80, NumPad7 = 81, NumPad8 = 82, NumPad9 = 83,
        Multiply = 84, Add = 85, Separator = 86, Subtract = 87, Decimal = 88, Divide = 89,
        F1 = 90, F2 = 91, F3 = 92, F4 = 93, F5 = 94, F6 = 95, F7 = 96, F8 = 97, F9 = 98, F10 = 99, F11 = 100, F12 = 101,
        F13 = 102, F14 = 103, F15 = 104, F16 = 105, F17 = 106, F18 = 107, F19 = 108, F20 = 109, F21 = 110, F22 = 111, F23 = 112, F24 = 113,
        NumLock = 114, Scroll = 115,
        LeftShift = 116, RightShift = 117, LeftCtrl = 118, RightCtrl = 119, LeftAlt = 120, RightAlt = 121,
        Oem1 = 140, OemSemicolon = 140, OemPlus = 141, OemComma = 142, OemMinus = 143, OemPeriod = 144,
        Oem2 = 145, OemQuestion = 145, Oem3 = 146, OemTilde = 146,
        Oem4 = 149, OemOpenBrackets = 149, Oem5 = 150, OemPipe = 150,
        Oem6 = 151, OemCloseBrackets = 151, Oem7 = 152, OemQuotes = 152, Oem8 = 153, Oem102 = 154, OemBackslash = 154,
    }

    public enum MouseButton { Left, Middle, Right, XButton1, XButton2 }

    [Flags]
    public enum ModifierKeys
    {
        None = 0, Alt = 1, Control = 2, Shift = 4, Windows = 8,
    }
}

namespace System.ComponentModel
{
    public static class PropertyChangedEventManager
    {
        public static void AddHandler(INotifyPropertyChanged? source, EventHandler<PropertyChangedEventArgs>? handler, string propertyName)
        {
            if (source != null && handler != null)
                source.PropertyChanged += (s, e) => { if (string.IsNullOrEmpty(propertyName) || e.PropertyName == propertyName) handler(s, e); };
        }
        public static void RemoveHandler(INotifyPropertyChanged? source, EventHandler<PropertyChangedEventArgs>? handler, string propertyName) { }
    }
}
