using System.Runtime.InteropServices;
using SkiaSharp;

namespace System.Drawing {
    internal static class ColorSkiaExtensions {
        public static SKColor ToSKColor(this Color c) => new(c.R, c.G, c.B, c.A);
    }

    [Flags]
    public enum FontStyle { Regular = 0, Bold = 1, Italic = 2, Underline = 4, Strikeout = 8 }
    public enum GraphicsUnit { World = 0, Display = 1, Pixel = 2, Point = 3, Inch = 4, Document = 5, Millimeter = 6 }
    public enum StringAlignment { Near = 0, Center = 1, Far = 2 }
    public enum StringTrimming { None = 0, Character = 1, Word = 2, EllipsisCharacter = 3, EllipsisWord = 4, EllipsisPath = 5 }
    [Flags]
    public enum StringFormatFlags { DirectionRightToLeft = 1, DirectionVertical = 2, FitBlackBox = 4, DisplayFormatControl = 32, NoFontFallback = 1024, MeasureTrailingSpaces = 2048, NoWrap = 4096, LineLimit = 8192, NoClip = 16384 }
    public enum ContentAlignment { TopLeft = 1, TopCenter = 2, TopRight = 4, MiddleLeft = 16, MiddleCenter = 32, MiddleRight = 64, BottomLeft = 256, BottomCenter = 512, BottomRight = 1024 }
    public enum RotateFlipType { RotateNoneFlipNone = 0, Rotate90FlipNone = 1, Rotate180FlipNone = 2, Rotate270FlipNone = 3, RotateNoneFlipX = 4, Rotate90FlipX = 5, Rotate180FlipX = 6, Rotate270FlipX = 7, RotateNoneFlipY = 6, RotateNoneFlipXY = 2 }

    public class Icon : IDisposable {
        public Icon(string fileName) { }
        public Icon(Stream stream) { }
        public object Clone() => new Icon(Stream.Null);
        public void Dispose() { }
    }

    public class FontFamily : IDisposable {
        public string Name { get; }
        internal SKTypeface? CustomTypeface { get; }
        public static FontFamily GenericSansSerif { get; } = new("sans-serif");
        public static FontFamily GenericSerif { get; } = new("serif");
        public static FontFamily GenericMonospace { get; } = new("monospace");
        public static FontFamily[] Families => new[] { GenericSansSerif, GenericSerif, GenericMonospace };

        public FontFamily(string name) {
            Name = name ?? "sans-serif";
            CustomTypeface = FontCache.Resolve(Name);
        }
        internal FontFamily(string name, SKTypeface tf) {
            Name = name;
            CustomTypeface = tf;
        }
        public string GetName(int language) => Name;
        public bool IsStyleAvailable(FontStyle style) => true;
        public int GetEmHeight(FontStyle style) => 2048;
        public int GetCellAscent(FontStyle style) => 1600;
        public int GetCellDescent(FontStyle style) => 448;
        public int GetLineSpacing(FontStyle style) => 2048;
        public void Dispose() { }
    }

    public static class FontCache {
        private static readonly Dictionary<string, SKTypeface> _byName = new(StringComparer.OrdinalIgnoreCase);
        private static SKTypeface? _fallback;

        public static SKTypeface? FallbackTypeface {
            get => _fallback;
            set => _fallback = value;
        }

        public static void Register(string name, SKTypeface tf) {
            if (!string.IsNullOrEmpty(name)) _byName[name] = tf;
            if (!string.IsNullOrEmpty(tf.FamilyName)) _byName[tf.FamilyName] = tf;
            _fallback ??= tf;
        }

        public static SKTypeface? LoadFile(string path) {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try {
                var tf = SKTypeface.FromFile(path);
                if (tf != null) {
                    Register(Path.GetFileNameWithoutExtension(path), tf);
                    Register(tf.FamilyName, tf);
                    Console.WriteLine($"[FontCache] Loaded typeface '{tf.FamilyName}' from {path}");
                }
                return tf;
            } catch (Exception ex) {
                Console.Error.WriteLine($"[FontCache] Failed to load {path}: {ex.Message}");
                return null;
            }
        }

        public static SKTypeface? Resolve(string? name) {
            if (!string.IsNullOrEmpty(name) && _byName.TryGetValue(name, out var tf))
                return tf;
            if (_fallback != null) return _fallback;
            return SKTypeface.Default;
        }
    }

    public class Font : IDisposable, ICloneable {
        public FontFamily FontFamily { get; }
        public string Name => FontFamily.Name;
        public float Size { get; }
        public float SizeInPoints => Unit == GraphicsUnit.Pixel ? Size * (72f / 96f) : Size;
        public FontStyle Style { get; }
        public GraphicsUnit Unit { get; }
        public bool Bold => (Style & FontStyle.Bold) != 0;
        public bool Italic => (Style & FontStyle.Italic) != 0;
        public float Height => GetHeight();
        internal SKTypeface Typeface => FontFamily.CustomTypeface ?? FontCache.Resolve(FontFamily.Name) ?? SKTypeface.Default;
        internal float PixelSize => Unit switch {
            GraphicsUnit.Point => Size * (96f / 72f),
            _ => Size
        };

        public Font(string familyName, float emSize) : this(new FontFamily(familyName), emSize, FontStyle.Regular, GraphicsUnit.Point) { }
        public Font(string familyName, float emSize, FontStyle style) : this(new FontFamily(familyName), emSize, style, GraphicsUnit.Point) { }
        public Font(string familyName, float emSize, GraphicsUnit unit) : this(new FontFamily(familyName), emSize, FontStyle.Regular, unit) { }
        public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit) : this(new FontFamily(familyName), emSize, style, unit) { }
        public Font(FontFamily family, float emSize) : this(family, emSize, FontStyle.Regular, GraphicsUnit.Point) { }
        public Font(FontFamily family, float emSize, FontStyle style) : this(family, emSize, style, GraphicsUnit.Point) { }
        public Font(FontFamily family, float emSize, GraphicsUnit unit) : this(family, emSize, FontStyle.Regular, unit) { }
        public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit) {
            FontFamily = family ?? FontFamily.GenericSansSerif;
            Size = Math.Max(1f, emSize);
            Style = style;
            Unit = unit;
        }
        public float GetHeight() => PixelSize * 1.25f;
        public float GetHeight(Graphics g) => GetHeight();
        public float GetHeight(float dpi) => Size * (dpi / 72f) * 1.25f;
        public object Clone() => new Font(FontFamily, Size, Style, Unit);
        public void Dispose() { }
    }

    public class StringFormat : IDisposable {
        public StringAlignment Alignment { get; set; } = StringAlignment.Near;
        public StringAlignment LineAlignment { get; set; } = StringAlignment.Near;
        public StringFormatFlags FormatFlags { get; set; }
        public StringTrimming Trimming { get; set; }
        public static StringFormat GenericDefault => new();
        public static StringFormat GenericTypographic => new() { FormatFlags = StringFormatFlags.FitBlackBox | StringFormatFlags.LineLimit | StringFormatFlags.NoClip };
        public StringFormat() { }
        public StringFormat(StringFormatFlags options) { FormatFlags = options; }
        public void Dispose() { }
    }

    public abstract class Brush : IDisposable {
        internal abstract SKPaint ApplyToPaint(SKPaint paint, SKRect? bounds = null);
        public virtual void Dispose() { }
    }

    public sealed class SolidBrush : Brush {
        public Color Color { get; set; }
        public SolidBrush(Color color) { Color = color; }
        internal override SKPaint ApplyToPaint(SKPaint paint, SKRect? bounds = null) {
            paint.Shader = null;
            paint.Color = Color.ToSKColor();
            return paint;
        }
    }

    public static class Brushes {
        public static Brush Black => new SolidBrush(Color.Black);
        public static Brush White => new SolidBrush(Color.White);
        public static Brush Red => new SolidBrush(Color.Red);
        public static Brush Green => new SolidBrush(Color.Green);
        public static Brush Blue => new SolidBrush(Color.Blue);
        public static Brush Yellow => new SolidBrush(Color.Yellow);
        public static Brush Transparent => new SolidBrush(Color.Transparent);
        public static Brush Gray => new SolidBrush(Color.Gray);
        public static Brush DarkGray => new SolidBrush(Color.DarkGray);
    }

    public class Pen : IDisposable {
        public Color Color { get; set; }
        public float Width { get; set; }
        public Drawing2D.LineJoin LineJoin { get; set; }
        public Drawing2D.LineCap StartCap { get; set; }
        public Drawing2D.LineCap EndCap { get; set; }
        public Brush? Brush { get; set; }

        public Pen(Color color) : this(color, 1f) { }
        public Pen(Color color, float width) { Color = color; Width = width; }
        public Pen(Brush brush) : this(brush, 1f) { }
        public Pen(Brush brush, float width) { Brush = brush; Color = (brush as SolidBrush)?.Color ?? Color.Black; Width = width; }
        public void Dispose() { }
    }

    public abstract class Image : IDisposable {
        internal SKBitmap? SkBitmap { get; set; }
        public int Width => SkBitmap?.Width ?? 0;
        public int Height => SkBitmap?.Height ?? 0;
        public Size Size => new(Width, Height);
        public float HorizontalResolution => 96f;
        public float VerticalResolution => 96f;
        public Imaging.PixelFormat PixelFormat => Imaging.PixelFormat.Format32bppArgb;
        public static Image FromFile(string filename) => new Bitmap(filename);
        public static Image FromStream(Stream stream) => new Bitmap(stream);
        public virtual void Save(string filename) {
            if (SkBitmap == null) return;
            using var img = SKImage.FromBitmap(SkBitmap);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);
            using var fs = File.OpenWrite(filename);
            data.SaveTo(fs);
        }
        public virtual void Save(string filename, Imaging.ImageFormat format) => Save(filename);
        public virtual void Save(Stream stream, Imaging.ImageFormat format) {
            if (SkBitmap == null) return;
            using var img = SKImage.FromBitmap(SkBitmap);
            var skFmt = format == Imaging.ImageFormat.Jpeg ? SKEncodedImageFormat.Jpeg : SKEncodedImageFormat.Png;
            using var data = img.Encode(skFmt, 95);
            data.SaveTo(stream);
        }
        public void RotateFlip(RotateFlipType rotateFlipType) { }
        public virtual void Dispose() { SkBitmap?.Dispose(); SkBitmap = null; }
    }

    public sealed class Bitmap : Image {
        public Bitmap(int width, int height) : this(width, height, Imaging.PixelFormat.Format32bppArgb) { }
        public Bitmap(int width, int height, Graphics g) : this(width, height, Imaging.PixelFormat.Format32bppArgb) { }
        public Bitmap(int width, int height, Imaging.PixelFormat format) {
            int w = Math.Max(1, width);
            int h = Math.Max(1, height);
            SkBitmap = new SKBitmap(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            SkBitmap.Erase(SKColors.Transparent);
        }
        public Bitmap(int width, int height, int stride, Imaging.PixelFormat format, IntPtr scan0) : this(width, height, format) {
            if (scan0 != IntPtr.Zero && SkBitmap != null) {
                IntPtr dst = SkBitmap.GetPixels();
                int bytes = Math.Min(Math.Abs(stride) * height, SkBitmap.ByteCount);
                unsafe { Buffer.MemoryCopy((void*)scan0, (void*)dst, SkBitmap.ByteCount, bytes); }
            }
        }
        public Bitmap(string filename) {
            if (File.Exists(filename)) {
                var bytes = File.ReadAllBytes(filename);
                LoadFromBytes(bytes);
            }
            if (SkBitmap == null) {
                SkBitmap = new SKBitmap(1, 1, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            }
        }
        public Bitmap(Stream stream) {
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            LoadFromBytes(ms.ToArray());
            if (SkBitmap == null) {
                SkBitmap = new SKBitmap(1, 1, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            }
        }
        public Bitmap(Image original) : this(original.Width, original.Height) {
            if (original.SkBitmap != null && SkBitmap != null) {
                original.SkBitmap.CopyTo(SkBitmap, SKColorType.Rgba8888);
            }
        }
        public Bitmap(Image original, int width, int height) : this(original, new Size(width, height)) { }
        public Bitmap(Image original, Size newSize) {
            int w = Math.Max(1, newSize.Width);
            int h = Math.Max(1, newSize.Height);
            if (original.SkBitmap != null) {
                var resized = original.SkBitmap.Resize(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul), SKFilterQuality.Medium);
                SkBitmap = resized ?? new SKBitmap(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            } else {
                SkBitmap = new SKBitmap(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            }
        }

        private void LoadFromBytes(byte[] bytes) {
            try {
                using var decoded = SKBitmap.Decode(bytes);
                if (decoded != null) {
                    var target = new SKBitmap(decoded.Width, decoded.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
                    if (!decoded.CopyTo(target, SKColorType.Rgba8888)) {
                        using var canvas = new SKCanvas(target);
                        canvas.DrawBitmap(decoded, 0, 0);
                    }
                    SkBitmap = target;
                }
            } catch (Exception ex) {
                Console.Error.WriteLine($"[Bitmap] Decode failed: {ex.Message}");
            }
        }

        public Color GetPixel(int x, int y) {
            if (SkBitmap == null || x < 0 || y < 0 || x >= Width || y >= Height) return Color.Empty;
            var c = SkBitmap.GetPixel(x, y);
            return Color.FromArgb(c.Alpha, c.Red, c.Green, c.Blue);
        }

        public void SetPixel(int x, int y, Color color) {
            if (SkBitmap == null || x < 0 || y < 0 || x >= Width || y >= Height) return;
            SkBitmap.SetPixel(x, y, color.ToSKColor());
        }

        public void MakeTransparent() => MakeTransparent(Color.Black);
        public void MakeTransparent(Color transparentColor) {
            if (SkBitmap == null) return;
            var tr = transparentColor.R;
            var tg = transparentColor.G;
            var tb = transparentColor.B;
            int count = SkBitmap.Width * SkBitmap.Height;
            unsafe {
                byte* p = (byte*)SkBitmap.GetPixels();
                for (int i = 0; i < count; i++, p += 4) {
                    if (p[0] == tr && p[1] == tg && p[2] == tb) p[3] = 0;
                }
            }
        }

        public Imaging.BitmapData LockBits(Rectangle rect, Imaging.ImageLockMode flags, Imaging.PixelFormat format) {
            if (SkBitmap == null) return new Imaging.BitmapData();
            return new Imaging.BitmapData {
                Width = rect.Width,
                Height = rect.Height,
                Stride = SkBitmap.RowBytes,
                PixelFormat = format,
                Scan0 = SkBitmap.GetPixels() + rect.Y * SkBitmap.RowBytes + rect.X * 4
            };
        }

        public void UnlockBits(Imaging.BitmapData bitmapdata) { }

        public object Clone() => new Bitmap(this);
        public Bitmap Clone(RectangleF rect, Imaging.PixelFormat format) => Clone(new Rectangle((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height), format);
        public Bitmap Clone(Rectangle rect, Imaging.PixelFormat format) {
            var dst = new Bitmap(rect.Width, rect.Height, format);
            if (SkBitmap != null && dst.SkBitmap != null) {
                using var g = Graphics.FromImage(dst);
                g.DrawImage(this, new Rectangle(0, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
            }
            return dst;
        }
    }

    public sealed class Graphics : IDisposable {
        internal readonly SKCanvas _canvas;
        internal readonly SKBitmap _bitmap;
        public Drawing2D.SmoothingMode SmoothingMode { get; set; } = Drawing2D.SmoothingMode.AntiAlias;
        public Drawing2D.InterpolationMode InterpolationMode { get; set; } = Drawing2D.InterpolationMode.HighQualityBicubic;
        public Drawing2D.PixelOffsetMode PixelOffsetMode { get; set; } = Drawing2D.PixelOffsetMode.HighQuality;
        public Text.TextRenderingHint TextRenderingHint { get; set; } = Text.TextRenderingHint.AntiAlias;
        public Drawing2D.CompositingMode CompositingMode { get; set; } = Drawing2D.CompositingMode.SourceOver;
        public Drawing2D.CompositingQuality CompositingQuality { get; set; } = Drawing2D.CompositingQuality.HighQuality;
        public int TextContrast { get; set; } = 4;
        public GraphicsUnit PageUnit { get; set; } = GraphicsUnit.Pixel;
        public float DpiX => 96f;
        public float DpiY => 96f;

        private Graphics(SKBitmap bmp) {
            _bitmap = bmp;
            _canvas = new SKCanvas(bmp);
        }

        public static Graphics FromImage(Image image) {
            var bmp = image.SkBitmap ?? new SKBitmap(1, 1, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            return new Graphics(bmp);
        }

        public void Clear(Color color) => _canvas.Clear(color.ToSKColor());

        public void TranslateTransform(float dx, float dy) => _canvas.Translate(dx, dy);
        public void ScaleTransform(float sx, float sy) => _canvas.Scale(sx, sy);
        public void RotateTransform(float angle) => _canvas.RotateDegrees(angle);
        public void ResetTransform() => _canvas.ResetMatrix();
        public void SetClip(Rectangle rect) => _canvas.ClipRect(new SKRect(rect.X, rect.Y, rect.Right, rect.Bottom));
        public void ResetClip() { }

        public void FillRectangle(Brush brush, float x, float y, float w, float h) {
            using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill };
            var rect = new SKRect(x, y, x + w, y + h);
            brush.ApplyToPaint(paint, rect);
            _canvas.DrawRect(rect, paint);
        }
        public void FillRectangle(Brush brush, int x, int y, int w, int h) => FillRectangle(brush, (float)x, y, w, h);
        public void FillRectangle(Brush brush, Rectangle rect) => FillRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);
        public void FillRectangle(Brush brush, RectangleF rect) => FillRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);

        public void DrawRectangle(Pen pen, float x, float y, float w, float h) {
            using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = pen.Color.ToSKColor(), StrokeWidth = pen.Width };
            _canvas.DrawRect(new SKRect(x, y, x + w, y + h), paint);
        }
        public void DrawRectangle(Pen pen, int x, int y, int w, int h) => DrawRectangle(pen, (float)x, y, w, h);
        public void DrawRectangle(Pen pen, Rectangle rect) => DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);

        public void DrawLine(Pen pen, float x1, float y1, float x2, float y2) {
            using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = pen.Color.ToSKColor(), StrokeWidth = pen.Width };
            _canvas.DrawLine(x1, y1, x2, y2, paint);
        }
        public void DrawLine(Pen pen, int x1, int y1, int x2, int y2) => DrawLine(pen, (float)x1, y1, x2, y2);

        public void FillEllipse(Brush brush, float x, float y, float w, float h) {
            using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill };
            var rect = new SKRect(x, y, x + w, y + h);
            brush.ApplyToPaint(paint, rect);
            _canvas.DrawOval(rect, paint);
        }

        public void FillPath(Brush brush, Drawing2D.GraphicsPath path) {
            using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Fill };
            path._path.GetBounds(out var bounds);
            brush.ApplyToPaint(paint, bounds);
            _canvas.DrawPath(path._path, paint);
        }

        public void DrawPath(Pen pen, Drawing2D.GraphicsPath path) {
            using var paint = new SKPaint {
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                Color = pen.Color.ToSKColor(),
                StrokeWidth = pen.Width,
                StrokeJoin = pen.LineJoin switch {
                    Drawing2D.LineJoin.Round => SKStrokeJoin.Round,
                    Drawing2D.LineJoin.Bevel => SKStrokeJoin.Bevel,
                    _ => SKStrokeJoin.Miter
                },
                StrokeCap = SKStrokeCap.Round
            };
            _canvas.DrawPath(path._path, paint);
        }

        public void DrawImage(Image image, float x, float y) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap, x, y);
        }
        public void DrawImage(Image image, int x, int y) => DrawImage(image, (float)x, y);
        public void DrawImage(Image image, Point p) => DrawImage(image, (float)p.X, p.Y);
        public void DrawImage(Image image, Rectangle destRect) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap, new SKRect(destRect.X, destRect.Y, destRect.Right, destRect.Bottom));
        }
        public void DrawImage(Image image, RectangleF destRect) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap, new SKRect(destRect.X, destRect.Y, destRect.Right, destRect.Bottom));
        }
        public void DrawImage(Image image, int x, int y, Rectangle srcRect, GraphicsUnit srcUnit) => DrawImage(image, new Rectangle(x, y, srcRect.Width, srcRect.Height), srcRect, srcUnit);
        public void DrawImage(Image image, int x, int y, int width, int height) => DrawImage(image, new Rectangle(x, y, width, height));
        public void DrawImage(Image image, float x, float y, float width, float height) => DrawImage(image, new RectangleF(x, y, width, height));
        public void DrawImage(Image image, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap,
                new SKRect(srcRect.X, srcRect.Y, srcRect.Right, srcRect.Bottom),
                new SKRect(destRect.X, destRect.Y, destRect.Right, destRect.Bottom));
        }
        public void DrawImage(Image image, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap,
                new SKRect(srcRect.X, srcRect.Y, srcRect.Right, srcRect.Bottom),
                new SKRect(destRect.X, destRect.Y, destRect.Right, destRect.Bottom));
        }
        public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcW, int srcH, GraphicsUnit srcUnit, Imaging.ImageAttributes? attrs = null) {
            if (image.SkBitmap == null) return;
            _canvas.DrawBitmap(image.SkBitmap,
                new SKRect(srcX, srcY, srcX + srcW, srcY + srcH),
                new SKRect(destRect.X, destRect.Y, destRect.Right, destRect.Bottom));
        }

        public void DrawImageUnscaled(Image image, int x, int y) => DrawImage(image, x, y);
        public void DrawImageUnscaled(Image image, Point p) => DrawImage(image, p);

        private SKPaint MakeTextPaint(Font font) => new() {
            IsAntialias = true,
            Typeface = font.Typeface,
            TextSize = font.PixelSize,
            FakeBoldText = font.Bold,
            TextSkewX = font.Italic ? -0.2f : 0f,
            SubpixelText = true,
            LcdRenderText = false
        };

        public SizeF MeasureString(string text, Font font) => MeasureString(text, font, int.MaxValue, null);
        public SizeF MeasureString(string text, Font font, int width) => MeasureString(text, font, width, null);
        public SizeF MeasureString(string text, Font font, PointF origin, StringFormat? format) => MeasureString(text, font, int.MaxValue, format);
        public SizeF MeasureString(string text, Font font, SizeF layoutArea, StringFormat? format) => MeasureString(text, font, (int)layoutArea.Width, format);
        public SizeF MeasureString(string text, Font font, int width, StringFormat? format) {
            if (string.IsNullOrEmpty(text)) return SizeF.Empty;
            using var paint = MakeTextPaint(font);
            var w = paint.MeasureText(text);
            var h = font.PixelSize * 1.3f;
            return new SizeF(w + 4f, h);
        }

        public void DrawString(string s, Font font, Brush brush, float x, float y) => DrawString(s, font, brush, new PointF(x, y), null);
        public void DrawString(string s, Font font, Brush brush, PointF point) => DrawString(s, font, brush, point, null);
        public void DrawString(string s, Font font, Brush brush, PointF point, StringFormat? format) {
            if (string.IsNullOrEmpty(s)) return;
            using var paint = MakeTextPaint(font);
            var metrics = paint.FontMetrics;
            float baseline = point.Y - metrics.Ascent;
            float drawX = point.X;
            if (format != null) {
                float w = paint.MeasureText(s);
                if (format.Alignment == StringAlignment.Center) drawX -= w * 0.5f;
                else if (format.Alignment == StringAlignment.Far) drawX -= w;
            }
            brush.ApplyToPaint(paint, new SKRect(drawX, point.Y, drawX + paint.MeasureText(s), point.Y + font.PixelSize));
            _canvas.DrawText(s, drawX, baseline, paint);
        }
        public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle) => DrawString(s, font, brush, layoutRectangle, null);
        public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle, StringFormat? format) {
            if (string.IsNullOrEmpty(s)) return;
            using var paint = MakeTextPaint(font);
            var metrics = paint.FontMetrics;
            float w = paint.MeasureText(s);
            float drawX = layoutRectangle.X;
            float drawY = layoutRectangle.Y;
            if (format != null) {
                if (format.Alignment == StringAlignment.Center) drawX += (layoutRectangle.Width - w) * 0.5f;
                else if (format.Alignment == StringAlignment.Far) drawX += layoutRectangle.Width - w;
                if (format.LineAlignment == StringAlignment.Center) drawY += (layoutRectangle.Height - font.PixelSize) * 0.5f;
                else if (format.LineAlignment == StringAlignment.Far) drawY += layoutRectangle.Height - font.PixelSize;
            }
            brush.ApplyToPaint(paint, new SKRect(layoutRectangle.X, layoutRectangle.Y, layoutRectangle.Right, layoutRectangle.Bottom));
            _canvas.DrawText(s, drawX, drawY - metrics.Ascent, paint);
        }

        public void Dispose() {
            _canvas.Flush();
            _canvas.Dispose();
        }
    }
}

namespace System.Drawing.Drawing2D {
    public enum SmoothingMode { Default, HighSpeed, HighQuality, None, AntiAlias, Invalid = -1 }
    public enum InterpolationMode { Default, Low, High, Bilinear, Bicubic, NearestNeighbor, HighQualityBilinear, HighQualityBicubic, Invalid = -1 }
    public enum PixelOffsetMode { Default, HighSpeed, HighQuality, None, Half, Invalid = -1 }
    public enum CompositingMode { SourceOver, SourceCopy }
    public enum CompositingQuality { Default, HighSpeed, HighQuality, GammaCorrected, AssumeLinear, Invalid = -1 }
    public enum LinearGradientMode { Horizontal, Vertical, ForwardDiagonal, BackwardDiagonal }
    public enum LineJoin { Miter, Bevel, Round, MiterClipped }
    public enum LineCap { Flat = 0, Square = 1, Round = 2, Triangle = 3 }
    public enum FillMode { Alternate, Winding }

    public sealed class LinearGradientBrush : Brush {
        public Color StartColor { get; }
        public Color EndColor { get; }
        public LinearGradientMode Mode { get; }
        public RectangleF Bounds { get; }

        public LinearGradientBrush(Point p1, Point p2, Color c1, Color c2) {
            StartColor = c1; EndColor = c2;
            Bounds = new RectangleF(p1.X, p1.Y, p2.X - p1.X, p2.Y - p1.Y);
        }
        public LinearGradientBrush(PointF p1, PointF p2, Color c1, Color c2) {
            StartColor = c1; EndColor = c2;
            Bounds = new RectangleF(p1.X, p1.Y, p2.X - p1.X, p2.Y - p1.Y);
        }
        public LinearGradientBrush(Rectangle rect, Color c1, Color c2, LinearGradientMode mode)
            : this((RectangleF)rect, c1, c2, mode) { }
        public LinearGradientBrush(RectangleF rect, Color c1, Color c2, LinearGradientMode mode) {
            StartColor = c1; EndColor = c2; Mode = mode; Bounds = rect;
        }
        public LinearGradientBrush(Rectangle rect, Color c1, Color c2, float angle)
            : this((RectangleF)rect, c1, c2, LinearGradientMode.Vertical) { }
        public LinearGradientBrush(RectangleF rect, Color c1, Color c2, float angle)
            : this(rect, c1, c2, LinearGradientMode.Vertical) { }

        internal override SKPaint ApplyToPaint(SKPaint paint, SKRect? bounds = null) {
            var r = bounds ?? new SKRect(Bounds.X, Bounds.Y, Bounds.Right, Bounds.Bottom);
            SKPoint s, e;
            if (Mode == LinearGradientMode.Horizontal) {
                s = new SKPoint(r.Left, r.Top); e = new SKPoint(r.Right, r.Top);
            } else {
                s = new SKPoint(r.Left, r.Top); e = new SKPoint(r.Left, r.Bottom);
            }
            paint.Shader = SKShader.CreateLinearGradient(s, e, new[] { StartColor.ToSKColor(), EndColor.ToSKColor() }, null, SKShaderTileMode.Clamp);
            return paint;
        }
    }

    public sealed class GraphicsPath : IDisposable {
        internal readonly SKPath _path = new();
        public FillMode FillMode { get; set; } = FillMode.Alternate;

        public void AddString(string s, FontFamily family, int style, float emSize, Point origin, StringFormat? format)
            => AddString(s, family, style, emSize, new PointF(origin.X, origin.Y), format);

        public void AddString(string s, FontFamily family, int style, float emSize, PointF origin, StringFormat? format) {
            if (string.IsNullOrEmpty(s)) return;
            var tf = family.CustomTypeface ?? FontCache.Resolve(family.Name) ?? SKTypeface.Default;
            using var paint = new SKPaint {
                IsAntialias = true,
                Typeface = tf,
                TextSize = emSize,
                FakeBoldText = ((FontStyle)style & FontStyle.Bold) != 0,
                TextSkewX = ((FontStyle)style & FontStyle.Italic) != 0 ? -0.2f : 0f
            };
            float drawX = origin.X;
            if (format != null) {
                float w = paint.MeasureText(s);
                if (format.Alignment == StringAlignment.Center) drawX -= w * 0.5f;
                else if (format.Alignment == StringAlignment.Far) drawX -= w;
            }
            using var textPath = paint.GetTextPath(s, drawX, origin.Y - paint.FontMetrics.Ascent);
            _path.AddPath(textPath);
        }

        public void AddString(string s, FontFamily family, int style, float emSize, Rectangle layoutRect, StringFormat? format)
            => AddString(s, family, style, emSize, new RectangleF(layoutRect.X, layoutRect.Y, layoutRect.Width, layoutRect.Height), format);

        public void AddString(string s, FontFamily family, int style, float emSize, RectangleF layoutRect, StringFormat? format) {
            if (string.IsNullOrEmpty(s)) return;
            var tf = family.CustomTypeface ?? FontCache.Resolve(family.Name) ?? SKTypeface.Default;
            using var paint = new SKPaint {
                IsAntialias = true,
                Typeface = tf,
                TextSize = emSize,
                FakeBoldText = ((FontStyle)style & FontStyle.Bold) != 0,
                TextSkewX = ((FontStyle)style & FontStyle.Italic) != 0 ? -0.2f : 0f
            };
            float drawX = layoutRect.X;
            float drawY = layoutRect.Y;
            if (format != null) {
                if (format.Alignment == StringAlignment.Center) {
                    float w = paint.MeasureText(s);
                    drawX += (layoutRect.Width - w) * 0.5f;
                } else if (format.Alignment == StringAlignment.Far) {
                    float w = paint.MeasureText(s);
                    drawX += layoutRect.Width - w;
                }
                if (format.LineAlignment == StringAlignment.Center) {
                    drawY += (layoutRect.Height - emSize) * 0.5f;
                } else if (format.LineAlignment == StringAlignment.Far) {
                    drawY += layoutRect.Height - emSize;
                }
            }
            using var textPath = paint.GetTextPath(s, drawX, drawY - paint.FontMetrics.Ascent);
            _path.AddPath(textPath);
        }

        public RectangleF GetBounds() {
            _path.GetBounds(out var r);
            return new RectangleF(r.Left, r.Top, r.Width, r.Height);
        }
        public void AddRectangle(RectangleF rect) => _path.AddRect(new SKRect(rect.X, rect.Y, rect.Right, rect.Bottom));
        public void Dispose() => _path.Dispose();
    }
}

namespace System.Drawing.Imaging {
    public enum PixelFormat {
        Format32bppArgb = 2498570,
        Format32bppPArgb = 925707,
        Format32bppRgb = 139273,
        Format24bppRgb = 137224,
        Format16bppRgb565 = 135174,
        Format8bppIndexed = 198659,
        DontCare = 0,
        Undefined = 0
    }
    public enum ImageLockMode { ReadOnly = 1, WriteOnly = 2, ReadWrite = 3, UserInputBuffer = 4 }
    public sealed class BitmapData {
        public int Width { get; set; }
        public int Height { get; set; }
        public int Stride { get; set; }
        public PixelFormat PixelFormat { get; set; }
        public IntPtr Scan0 { get; set; }
    }
    public sealed class ImageFormat {
        public static ImageFormat Png { get; } = new();
        public static ImageFormat Jpeg { get; } = new();
        public static ImageFormat Bmp { get; } = new();
        public static ImageFormat Gif { get; } = new();
    }
    public sealed class ImageAttributes : IDisposable {
        public void SetColorMatrix(ColorMatrix cm) { }
        public void Dispose() { }
    }
    public sealed class ColorMatrix {
        public float Matrix33 { get; set; } = 1f;
    }
}

namespace System.Drawing.Text {
    public enum TextRenderingHint { SystemDefault, SingleBitPerPixelGridFit, SingleBitPerPixel, AntiAliasGridFit, AntiAlias, ClearTypeGridFit }

    public sealed class InstalledFontCollection : IDisposable {
        public FontFamily[] Families => FontFamily.Families;
        public void Dispose() { }
    }

    public sealed class PrivateFontCollection : IDisposable {
        private readonly List<FontFamily> _families = new();
        public FontFamily[] Families => _families.ToArray();

        public void AddFontFile(string filename) {
            var tf = FontCache.LoadFile(filename);
            if (tf != null) {
                _families.Add(new FontFamily(tf.FamilyName, tf));
            }
        }
        public void Dispose() { }
    }
}
