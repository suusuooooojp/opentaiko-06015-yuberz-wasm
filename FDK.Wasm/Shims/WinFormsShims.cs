using System.Drawing;

namespace System.Windows.Forms {
    public enum DialogResult { None = 0, OK = 1, Cancel = 2, Abort = 3, Retry = 4, Ignore = 5, Yes = 6, No = 7 }
    public enum MessageBoxButtons { OK = 0, OKCancel = 1, AbortRetryIgnore = 2, YesNoCancel = 3, YesNo = 4, RetryCancel = 5 }
    public enum MessageBoxIcon { None = 0, Error = 16, Hand = 16, Question = 32, Exclamation = 48, Warning = 48, Information = 64, Asterisk = 64 }
    public enum FormBorderStyle { None = 0, FixedSingle = 1, Fixed3D = 2, FixedDialog = 3, Sizable = 4, FixedToolWindow = 5, SizableToolWindow = 6 }
    public enum FormWindowState { Normal = 0, Minimized = 1, Maximized = 2 }
    public enum FormStartPosition { Manual = 0, CenterScreen = 1, WindowsDefaultLocation = 2, WindowsDefaultBounds = 3, CenterParent = 4 }
    public enum CloseReason { None = 0, WindowsShutDown = 1, MdiFormClosing = 2, UserClosing = 3, TaskManagerClosing = 4, FormOwnerClosing = 5, ApplicationExitCall = 6 }
    public enum ImeMode { Inherit = -1, NoControl = 0, On = 1, Off = 2, Disable = 3, Hiragana = 4, Katakana = 5, KatakanaHalf = 6, AlphaFull = 7, Alpha = 8, HangulFull = 9, Hangul = 10, Close = 11, OnHalf = 12 }
    public enum CursorsKind { Default, Arrow, Hand }
    public enum Keys {
        None = 0, Back = 8, Tab = 9, Enter = 13, Return = 13, ShiftKey = 16, ControlKey = 17, Menu = 18,
        Escape = 27, Space = 32, Left = 37, Up = 38, Right = 39, Down = 40, Delete = 46,
        F1 = 112, F2 = 113, F3 = 114, F4 = 115, F5 = 116, F6 = 117, F7 = 118, F8 = 119, F9 = 120, F10 = 121, F11 = 122, F12 = 123,
        A = 65, B = 66, C = 67, D = 68, E = 69, F = 70, G = 71, H = 72, I = 73, J = 74, K = 75, L = 76, M = 77,
        N = 78, O = 79, P = 80, Q = 81, R = 82, S = 83, T = 84, U = 85, V = 86, W = 87, X = 88, Y = 89, Z = 90,
        BrowserSearch = 300, BrowserStop = 301, BrowserBack = 302, BrowserForward = 303, BrowserRefresh = 304, BrowserFavorites = 305, BrowserHome = 306, OemBackslash = 307, Oem1 = 308, Oem2 = 309, Oem3 = 310, Oem4 = 311, Oem5 = 312, Oem6 = 313, Oem7 = 314, Oem8 = 315, Oem102 = 316, OemClear = 317, Oemcomma = 318, OemMinus = 319, OemPeriod = 320, OemPipe = 321, Oemplus = 500, OemPlus = 322, OemQuestion = 323, OemQuotes = 324, OemSemicolon = 325, Oemtilde = 326, OemOpenBrackets = 327, OemCloseBrackets = 328, D0 = 329, D1 = 330, D2 = 331, D3 = 332, D4 = 333, D5 = 334, D6 = 335, D7 = 336, D8 = 337, D9 = 338, NumPad0 = 339, NumPad1 = 340, NumPad2 = 341, NumPad3 = 342, NumPad4 = 343, NumPad5 = 344, NumPad6 = 345, NumPad7 = 346, NumPad8 = 347, NumPad9 = 348, Add = 349, Subtract = 350, Multiply = 351, Divide = 352, Decimal = 353, Separator = 354, NumLock = 355, Scroll = 356, Pause = 357, CapsLock = 358, Capital = 359, Insert = 360, Home = 361, End = 362, PageUp = 363, PageDown = 364, Prior = 365, Next = 366, PrintScreen = 367, Snapshot = 368, LShiftKey = 369, RShiftKey = 370, LControlKey = 371, RControlKey = 372, LMenu = 373, RMenu = 374, LWin = 375, RWin = 376, Apps = 377, VolumeMute = 378, VolumeDown = 379, VolumeUp = 380, MediaNextTrack = 381, MediaPreviousTrack = 382, MediaStop = 383, MediaPlayPause = 384, LaunchMail = 385, SelectMedia = 386, LaunchApplication1 = 387, LaunchApplication2 = 388, F13 = 389, F14 = 390, F15 = 391, F16 = 392, F17 = 393, F18 = 394, F19 = 395, F20 = 396, F21 = 397, F22 = 398, F23 = 399, F24 = 400, KanaMode = 401, KanjiMode = 402, IMEConvert = 403, IMENonconvert = 404, IMEAccept = 405, IMEModeChange = 406, Sleep = 407, Backslash = 408, Oem102_ = 409,
        Alt = 262144, Control = 131072, Shift = 65536, KeyCode = 65535
    }
    [Flags]
    public enum MouseButtons { None = 0, Left = 0x100000, Right = 0x200000, Middle = 0x400000 }
    [Flags]
    public enum ControlStyles {
        ContainerControl = 1, UserPaint = 2, Opaque = 4, ResizeRedraw = 16, AllPaintingInWmPaint = 8192,
        OptimizedDoubleBuffer = 131072, DoubleBuffer = 65536, Selectable = 512, UserMouse = 1024
    }

    public class MessageBox {
        public static DialogResult Show(string text) {
            Console.WriteLine("[MessageBox] " + text);
            return DialogResult.OK;
        }
        public static DialogResult Show(string text, string caption) {
            Console.WriteLine($"[MessageBox:{caption}] {text}");
            return DialogResult.OK;
        }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) => Show(text, caption);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => Show(text, caption);
        public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => Show(text, caption);
    }

    public interface IWin32Window { IntPtr Handle { get; } }

    public class Cursor {
        public static void Show() { }
        public static void Hide() { }
        public static Point Position { get; set; }
    }

    public class Screen {
        public static Screen PrimaryScreen { get; } = new();
        public static Screen[] AllScreens { get; } = new[] { PrimaryScreen };
        public Rectangle Bounds { get; } = new(0, 0, 1280, 720);
        public Rectangle WorkingArea { get; } = new(0, 0, 1280, 720);
        public string DeviceName { get; } = "WEB";
        public static Screen FromHandle(IntPtr hwnd) => PrimaryScreen;
        public static Screen FromControl(Control control) => PrimaryScreen;
        public static Rectangle GetBounds(Control c) => PrimaryScreen.Bounds;
        public static Rectangle GetWorkingArea(Control c) => PrimaryScreen.WorkingArea;
    }

    public struct Message {
        public IntPtr HWnd;
        public int Msg;
        public IntPtr WParam;
        public IntPtr LParam;
        public IntPtr Result;
    }

    public class PaintEventArgs : EventArgs {
        public Graphics Graphics { get; } = Graphics.FromImage(new Bitmap(1, 1));
        public Rectangle ClipRectangle { get; }
    }

    public class KeyEventArgs : EventArgs {
        public Keys KeyData { get; }
        public Keys KeyCode => KeyData & Keys.KeyCode;
        public bool Alt => (KeyData & Keys.Alt) != 0;
        public bool Control => (KeyData & Keys.Control) != 0;
        public bool Shift => (KeyData & Keys.Shift) != 0;
        public bool Handled { get; set; }
        public bool SuppressKeyPress { get; set; }
        public KeyEventArgs(Keys keyData) { KeyData = keyData; }
    }

    public class KeyPressEventArgs : EventArgs {
        public char KeyChar { get; set; }
        public bool Handled { get; set; }
        public KeyPressEventArgs(char keyChar) { KeyChar = keyChar; }
    }

    public class MouseEventArgs : EventArgs {
        public MouseButtons Button { get; }
        public int Clicks { get; }
        public int X { get; }
        public int Y { get; }
        public int Delta { get; }
        public Point Location => new(X, Y);
        public MouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta) {
            Button = button; Clicks = clicks; X = x; Y = y; Delta = delta;
        }
    }

    public class FormClosingEventArgs : System.ComponentModel.CancelEventArgs {
        public CloseReason CloseReason { get; }
        public FormClosingEventArgs(CloseReason reason, bool cancel) : base(cancel) { CloseReason = reason; }
    }

    public class FormClosedEventArgs : EventArgs {
        public CloseReason CloseReason { get; }
        public FormClosedEventArgs(CloseReason reason) { CloseReason = reason; }
    }

    public delegate void MethodInvoker();
    public delegate void PaintEventHandler(object? sender, PaintEventArgs e);
    public delegate void KeyEventHandler(object? sender, KeyEventArgs e);
    public delegate void KeyPressEventHandler(object? sender, KeyPressEventArgs e);
    public delegate void MouseEventHandler(object? sender, MouseEventArgs e);
    public delegate void FormClosingEventHandler(object? sender, FormClosingEventArgs e);
    public delegate void FormClosedEventHandler(object? sender, FormClosedEventArgs e);

    public class Control : IDisposable, IWin32Window {
        public IntPtr Handle => new(1);
        public bool IsHandleCreated => true;
        public bool IsDisposed { get; private set; }
        public bool Visible { get; set; } = true;
        public bool Enabled { get; set; } = true;
        public bool Focused => true;
        public string Text { get; set; } = "";
        public int Left { get; set; }
        public int Top { get; set; }
        public int Width { get; set; } = 1280;
        public int Height { get; set; } = 720;
        public Point Location { get => new(Left, Top); set { Left = value.X; Top = value.Y; } }
        public Size Size { get => new(Width, Height); set { Width = value.Width; Height = value.Height; } }
        public Size ClientSize { get => new(Width, Height); set { Width = value.Width; Height = value.Height; } }
        public Rectangle ClientRectangle => new(0, 0, Width, Height);
        public Color BackColor { get; set; } = Color.Black;
        public ImeMode ImeMode { get; set; }
        public bool InvokeRequired => false;
        public static bool IsKeyLocked(Keys keyVal) => false;

        public event EventHandler? Resize;
        public event EventHandler? SizeChanged;
        public event EventHandler? ClientSizeChanged;
        public event EventHandler? LocationChanged;
        public event PaintEventHandler? Paint;
        public event KeyEventHandler? KeyDown;
        public event KeyEventHandler? KeyUp;
        public event KeyPressEventHandler? KeyPress;
        public event MouseEventHandler? MouseDown;
        public event MouseEventHandler? MouseUp;
        public event MouseEventHandler? MouseMove;
        public event MouseEventHandler? MouseWheel;
        public event MouseEventHandler? MouseDoubleClick;

        public void Invalidate() { }
        public void Update() { }
        public void Refresh() { }
        public void SuspendLayout() { }
        public void ResumeLayout(bool performLayout = true) { }
        public void SetStyle(ControlStyles flag, bool value) { }
        public object? Invoke(Delegate method) => method.DynamicInvoke();
        public IAsyncResult? BeginInvoke(Delegate method) { method.DynamicInvoke(); return null; }
        protected virtual void OnCreateControl() { }
        protected virtual void OnResize(EventArgs e) => Resize?.Invoke(this, e);
        protected virtual void OnSizeChanged(EventArgs e) => SizeChanged?.Invoke(this, e);
        protected virtual void OnClientSizeChanged(EventArgs e) => ClientSizeChanged?.Invoke(this, e);
        protected virtual void OnLocationChanged(EventArgs e) => LocationChanged?.Invoke(this, e);
        protected virtual void OnPaint(PaintEventArgs e) => Paint?.Invoke(this, e);
        protected virtual void OnKeyDown(KeyEventArgs e) => KeyDown?.Invoke(this, e);
        protected virtual void OnKeyUp(KeyEventArgs e) => KeyUp?.Invoke(this, e);
        protected virtual void OnKeyPress(KeyPressEventArgs e) => KeyPress?.Invoke(this, e);
        protected virtual void OnMouseDown(MouseEventArgs e) => MouseDown?.Invoke(this, e);
        protected virtual void OnMouseUp(MouseEventArgs e) => MouseUp?.Invoke(this, e);
        protected virtual void OnMouseMove(MouseEventArgs e) => MouseMove?.Invoke(this, e);
        protected virtual void OnMouseWheel(MouseEventArgs e) => MouseWheel?.Invoke(this, e);
        protected virtual void OnMouseDoubleClick(MouseEventArgs e) => MouseDoubleClick?.Invoke(this, e);
        protected virtual void WndProc(ref Message m) { }
        protected virtual void Dispose(bool disposing) { IsDisposed = true; }
        public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }
    }

    public class Form : Control {
        public FormBorderStyle FormBorderStyle { get; set; } = FormBorderStyle.Sizable;
        public FormWindowState WindowState { get; set; } = FormWindowState.Normal;
        public FormStartPosition StartPosition { get; set; } = FormStartPosition.CenterScreen;
        public bool MaximizeBox { get; set; } = true;
        public bool MinimizeBox { get; set; } = true;
        public bool TopMost { get; set; }
        public bool KeyPreview { get; set; }
        public bool ShowInTaskbar { get; set; } = true;
        public bool ShowIcon { get; set; } = true;
        public bool AllowDrop { get; set; }
        public bool AutoScaleMode { get; set; }
        public Size MinimumSize { get; set; }
        public Size MaximumSize { get; set; }
        public Size AutoScaleBaseSize { get; set; }
        public Rectangle DesktopBounds { get; set; } = new(0, 0, 1280, 720);
        public Icon? Icon { get; set; }
        public static Form? ActiveForm { get; set; }
        public Form() { ActiveForm = this; }

        public event EventHandler? Load;
        public event EventHandler? Shown;
        public event EventHandler? Activated;
        public event EventHandler? Deactivate;
        public event FormClosingEventHandler? FormClosing;
        public event FormClosedEventHandler? FormClosed;
        public event EventHandler? ResizeBegin;
        public event EventHandler? ResizeEnd;

        public void Show() { OnLoad(EventArgs.Empty); OnShown(EventArgs.Empty); }
        public void Hide() { Visible = false; }
        public void Close() { OnFormClosing(new FormClosingEventArgs(CloseReason.UserClosing, false)); OnFormClosed(new FormClosedEventArgs(CloseReason.UserClosing)); }
        public void Activate() => OnActivated(EventArgs.Empty);
        public void CenterToScreen() { }
        protected virtual void OnLoad(EventArgs e) => Load?.Invoke(this, e);
        protected virtual void OnShown(EventArgs e) => Shown?.Invoke(this, e);
        protected virtual void OnActivated(EventArgs e) => Activated?.Invoke(this, e);
        protected virtual void OnDeactivate(EventArgs e) => Deactivate?.Invoke(this, e);
        protected virtual void OnFormClosing(FormClosingEventArgs e) => FormClosing?.Invoke(this, e);
        protected virtual void OnFormClosed(FormClosedEventArgs e) => FormClosed?.Invoke(this, e);
        protected virtual void OnResizeBegin(EventArgs e) => ResizeBegin?.Invoke(this, e);
        protected virtual void OnResizeEnd(EventArgs e) => ResizeEnd?.Invoke(this, e);
        protected virtual void OnHandleCreated(EventArgs e) { }
    }

    public static class Application {
        public static string ExecutablePath { get; set; } = "/app/OpenTaiko.exe";
        public static string StartupPath { get; set; } = "/app";
        public static string ProductVersion { get; set; } = "0.5.4";
        public static event EventHandler? Idle;
        public static void EnableVisualStyles() { }
        public static void SetCompatibleTextRenderingDefault(bool defaultValue) { }
        public static void DoEvents() { }
        public static void Exit() { }
        public static void Run(Form form) { form.Show(); }
        public static void RaiseIdle() => Idle?.Invoke(null, EventArgs.Empty);
    }

    public static class Clipboard {
        public static void SetText(string text) { }
        public static string GetText() => "";
        public static bool ContainsText() => false;
    }

    public static class TextRenderer {
        private static Size MeasureCore(string text, Font? font) {
            if (string.IsNullOrEmpty(text)) return Size.Empty;
            if (font == null) return new Size(text.Length * 12, 20);
            using var paint = new SkiaSharp.SKPaint {
                IsAntialias = true,
                Typeface = font.Typeface,
                TextSize = font.PixelSize,
                FakeBoldText = font.Bold,
                TextSkewX = font.Italic ? -0.2f : 0f
            };
            float w = paint.MeasureText(text);
            var m = paint.FontMetrics;
            float h = Math.Max(font.PixelSize * 1.25f, m.Descent - m.Ascent);
            return new Size((int)Math.Ceiling(w) + 6, (int)Math.Ceiling(h) + 4);
        }
        public static Size MeasureText(string text, Font font) => MeasureCore(text, font);
        public static Size MeasureText(string text, Font font, Size proposedSize) => MeasureCore(text, font);
        public static Size MeasureText(string text, Font font, Size proposedSize, TextFormatFlags flags) => MeasureCore(text, font);
        public static Size MeasureText(IDeviceContext dc, string text, Font font, Size proposedSize, TextFormatFlags flags) => MeasureCore(text, font);
        public static void DrawText(Graphics g, string text, Font font, Point pt, Color foreColor) { if (g != null && !string.IsNullOrEmpty(text)) { using var b = new SolidBrush(foreColor); g.DrawString(text, font, b, pt.X, pt.Y); } }
        public static void DrawText(Graphics g, string text, Font font, Rectangle bounds, Color foreColor, TextFormatFlags flags = TextFormatFlags.Default) { if (g != null && !string.IsNullOrEmpty(text)) { using var b = new SolidBrush(foreColor); var sf = new StringFormat(); if ((flags & TextFormatFlags.HorizontalCenter) != 0) sf.Alignment = StringAlignment.Center; else if ((flags & TextFormatFlags.Right) != 0) sf.Alignment = StringAlignment.Far; g.DrawString(text, font, b, bounds, sf); } }
    }

    public interface IDeviceContext { }

    [Flags]
    public enum TextFormatFlags {
        Default = 0, NoPadding = 0x10000000, Left = 0, HorizontalCenter = 1, Right = 2,
        Top = 0, VerticalCenter = 4, Bottom = 8, WordBreak = 16, SingleLine = 32, NoClip = 256,
        TextBoxControl = 0x2000, NoPrefix = 0x800
    }
}

namespace System.Windows.Forms.VisualStyles {
    public enum VerticalAlignment { Top, Center, Bottom }
}

namespace System.Windows.Input {
    public interface ICommand { }
}
