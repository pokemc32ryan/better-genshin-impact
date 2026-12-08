using System;
using System.IO;

namespace System.Drawing
{
    public enum FontStyle
    {
        Regular = 0,
        Bold = 1,
        Italic = 2,
        Underline = 4,
        Strikeout = 8,
    }

    public enum GraphicsUnit
    {
        World = 0,
        Display = 1,
        Pixel = 2,
        Point = 3,
        Inch = 4,
        Document = 5,
        Millimeter = 6,
    }

    public enum StringAlignment
    {
        Near = 0,
        Center = 1,
        Far = 2,
    }

    [Flags]
    public enum StringFormatFlags
    {
        DirectionRightToLeft = 1,
        DirectionVertical = 2,
        FitBlackBox = 4,
        DisplayFormatControl = 32,
        NoFontFallback = 1024,
        MeasureTrailingSpaces = 2048,
        NoWrap = 4096,
        LineLimit = 8192,
        NoClip = 16384,
    }

    public enum StringTrimming
    {
        None = 0,
        Character = 1,
        Word = 2,
        EllipsisCharacter = 3,
        EllipsisWord = 4,
        EllipsisPath = 5,
    }

    public sealed class StringFormat : IDisposable
    {
        public StringAlignment Alignment { get; set; }
        public StringAlignment LineAlignment { get; set; }
        public StringFormatFlags FormatFlags { get; set; }
        public StringTrimming Trimming { get; set; }
        public void Dispose() { }
    }

    public class Pen : IDisposable
    {
        public Color Color { get; set; }
        public float Width { get; set; }
        public Pen(Color color, float width = 1f) { Color = color; Width = width; }
        public Pen(Brush brush, float width = 1f) { Color = (brush as SolidBrush)?.Color ?? Color.Red; Width = width; }
        public void Dispose() { }
    }

    public static class Pens
    {
        public static Pen Red { get; } = new(Color.Red);
        public static Pen Green { get; } = new(Color.Green);
        public static Pen Blue { get; } = new(Color.Blue);
        public static Pen Yellow { get; } = new(Color.Yellow);
        public static Pen White { get; } = new(Color.White);
        public static Pen Black { get; } = new(Color.Black);
        public static Pen Orange { get; } = new(Color.Orange);
        public static Pen Cyan { get; } = new(Color.Cyan);
        public static Pen Lime { get; } = new(Color.Lime);
        public static Pen Magenta { get; } = new(Color.Magenta);
        public static Pen Purple { get; } = new(Color.Purple);
        public static Pen Gray { get; } = new(Color.Gray);
        public static Pen LightPink { get; } = new(Color.LightPink);
    }

    public abstract class Brush : IDisposable
    {
        public void Dispose() { }
    }

    public sealed class SolidBrush : Brush
    {
        public Color Color { get; set; }
        public SolidBrush(Color color) => Color = color;
    }

    public static class Brushes
    {
        public static Brush Red { get; } = new SolidBrush(Color.Red);
        public static Brush Green { get; } = new SolidBrush(Color.Green);
        public static Brush Blue { get; } = new SolidBrush(Color.Blue);
        public static Brush Yellow { get; } = new SolidBrush(Color.Yellow);
        public static Brush White { get; } = new SolidBrush(Color.White);
        public static Brush Black { get; } = new SolidBrush(Color.Black);
        public static Brush Orange { get; } = new SolidBrush(Color.Orange);
        public static Brush Transparent { get; } = new SolidBrush(Color.Transparent);
    }

    public sealed class Font : IDisposable
    {
        public string Name { get; }
        public float Size { get; }
        public FontStyle Style { get; }
        public Font(string familyName, float emSize, FontStyle style = FontStyle.Regular, GraphicsUnit unit = GraphicsUnit.Point)
        {
            Name = familyName;
            Size = emSize;
            Style = style;
        }
        public void Dispose() { }
    }

    public abstract class Image : IDisposable
    {
        public int Width { get; protected set; }
        public int Height { get; protected set; }
        public Size Size => new(Width, Height);
        public void Save(string filename) { }
        public void Save(string filename, Imaging.ImageFormat format) { }
        public void Save(Stream stream, Imaging.ImageFormat format) { }
        public void Dispose() { }
    }

    public sealed class Bitmap : Image
    {
        public Bitmap(int width, int height) { Width = width; Height = height; }
        public Bitmap(string filename) { }
        public Bitmap(Stream stream) { }
        public Color GetPixel(int x, int y) => Color.Black;
        public void SetPixel(int x, int y, Color color) { }
    }

    public sealed class Graphics : IDisposable
    {
        public static Graphics FromImage(Image image) => new();
        public void DrawRectangle(Pen pen, int x, int y, int width, int height) { }
        public void DrawRectangle(Pen pen, Rectangle rect) { }
        public void FillRectangle(Brush brush, int x, int y, int width, int height) { }
        public void FillRectangle(Brush brush, float x, float y, float width, float height) { }
        public void FillRectangle(Brush brush, Rectangle rect) { }
        public void FillRectangle(Brush brush, RectangleF rect) { }
        public void DrawLine(Pen pen, int x1, int y1, int x2, int y2) { }
        public void DrawString(string s, Font font, Brush brush, float x, float y) { }
        public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle, StringFormat? format = null) { }
        public void Clear(Color color) { }
        public void Dispose() { }
    }

    namespace Imaging
    {
        public sealed class ImageFormat
        {
            public static ImageFormat Png { get; } = new();
            public static ImageFormat Jpeg { get; } = new();
            public static ImageFormat Bmp { get; } = new();
        }
    }
}
