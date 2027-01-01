using System.Drawing;
using System.Runtime.InteropServices;
using FDK;
using SkiaSharp;

namespace SlimDX {
    public class SlimDXException : Exception {
        public Result ResultCode { get; }
        public SlimDXException(string msg = "") : base(msg) { }
        public SlimDXException(Result code) : base(code.ToString()) { ResultCode = code; }
    }

    public enum ResultWatchFlags { None = 0, AlwaysIgnore = 1, Throw = 2 }
    public struct Result {
        public int Code;
        public Result(int code) { Code = code; }
        public static readonly Result Ok = new(0);
        public static Result Last { get; set; } = Ok;
        public bool Failure => Code < 0;
        public bool IsFailure => Code < 0;
        public bool Success => Code >= 0;
        public bool IsSuccess => Code >= 0;
        public static implicit operator int(Result r) => r.Code;
        public static implicit operator Result(int c) => new(c);
        public static Result GetResultFromWin32Error(int err) => new(err);
        public static bool operator ==(Result a, Result b) => a.Code == b.Code;
        public static bool operator !=(Result a, Result b) => a.Code != b.Code;
    }

    public static class Utilities {
        public static void Dispose<T>(ref T? disposable) where T : class, IDisposable {
            if (disposable != null) { disposable.Dispose(); disposable = null; }
        }
        public static unsafe void Write<T>(IntPtr ptr, T[] data, int offset, int count) where T : unmanaged {
            int size = sizeof(T) * count;
            fixed (T* src = &data[offset]) {
                Buffer.MemoryCopy(src, (void*)ptr, size, size);
            }
        }
        public static int SizeOf<T>() where T : struct => Marshal.SizeOf<T>();
        public static T Clamp<T>(T value, T min, T max) where T : IComparable<T> {
            if (value.CompareTo(min) < 0) return min;
            if (value.CompareTo(max) > 0) return max;
            return value;
        }
    }

    public class DisposeBase : IDisposable {
        public bool IsDisposed { get; protected set; }
        protected virtual void Dispose(bool disposing) { IsDisposed = true; }
        public virtual void Dispose() { Dispose(true); GC.SuppressFinalize(this); }
    }

    public class ComObject : DisposeBase {
        public IntPtr NativePointer { get; set; }
        public ComObject() { }
        public ComObject(IntPtr nativePtr) { NativePointer = nativePtr; }
    }

    public class DataRectangle {
        public DataRectangle(IntPtr dataPointer, int pitch) {
            DataPointer = dataPointer;
            Pitch = pitch;
            Data = new DataStream(dataPointer, Math.Max(1, pitch), true, true);
        }
        internal DataRectangle(IntPtr dataPointer, int pitch, long sizeInBytes) {
            DataPointer = dataPointer;
            Pitch = pitch;
            Data = new DataStream(dataPointer, Math.Max(1, sizeInBytes), true, true);
        }
        public IntPtr DataPointer { get; set; }
        public int Pitch { get; set; }
        public DataStream Data { get; set; }
    }

    public class DataStream : Stream {
        internal byte[] _buffer;
        private long _pos;
        public IntPtr DataPointer => IntPtr.Zero;
        public DataStream(int sizeInBytes, bool canRead, bool canWrite) {
            _buffer = new byte[Math.Max(1, sizeInBytes)];
        }
        private IntPtr _userPtr;
        public DataStream(IntPtr userBuffer, long sizeInBytes, bool canRead, bool canWrite) {
            _userPtr = userBuffer;
            _buffer = new byte[Math.Max(1, (int)sizeInBytes)];
        }
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => true;
        public override long Length => _buffer.Length;
        public override long Position { get => _pos; set => _pos = value; }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) {
            int n = (int)Math.Min(count, _buffer.Length - _pos);
            if (n > 0) { Array.Copy(_buffer, _pos, buffer, offset, n); _pos += n; }
            return n;
        }
        public override long Seek(long offset, SeekOrigin origin) {
            _pos = origin switch { SeekOrigin.Begin => offset, SeekOrigin.Current => _pos + offset, SeekOrigin.End => _buffer.Length + offset, _ => _pos };
            return _pos;
        }
        public override void SetLength(long value) { }
        public override void Write(byte[] buffer, int offset, int count) {
            int n = (int)Math.Min(count, _buffer.Length - _pos);
            if (n > 0) { Array.Copy(buffer, offset, _buffer, _pos, n); _pos += n; }
        }
        public unsafe void WriteRange(IntPtr src, int count) {
            if (src == IntPtr.Zero || count <= 0) return;
            if (_userPtr != IntPtr.Zero) {
                int n = Math.Min(count, _buffer.Length - (int)_pos);
                if (n > 0) {
                    // SystemDrawingShims Bitmap is already SKColorType.Rgba8888
                    Buffer.MemoryCopy((void*)src, (byte*)_userPtr + (int)_pos, _buffer.Length - (int)_pos, n);
                    _pos += n;
                }
                return;
            }
            if (_buffer.Length < _pos + count) Array.Resize(ref _buffer, (int)_pos + count);
            Marshal.Copy(src, _buffer, (int)_pos, count);
            _pos += count;
        }
        public void WriteRange<T>(T[] data) where T : unmanaged {
            var bytes = MemoryMarshal.AsBytes(data.AsSpan());
            int n = Math.Min(bytes.Length, _buffer.Length - (int)_pos);
            if (n > 0) { bytes.Slice(0, n).CopyTo(_buffer.AsSpan((int)_pos, n)); _pos += n; }
        }
        public void Write<T>(T value) where T : unmanaged {
            var span = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref value, 1));
            int n = Math.Min(span.Length, _buffer.Length - (int)_pos);
            if (n > 0) { span.Slice(0, n).CopyTo(_buffer.AsSpan((int)_pos, n)); _pos += n; }
        }
    }

    public static class Configuration {
        public static bool EnableObjectTracking { get; set; }
        public static bool DetectDoubleDispose { get; set; }
        public static bool ThrowOnError { get; set; }
        public static void AddResultWatch(Result code, ResultWatchFlags flags) { }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Vector2 {
        public float X, Y;
        public Vector2(float x, float y) { X = x; Y = y; }
        public static readonly Vector2 Zero = new(0, 0);
        public static readonly Vector2 One = new(1, 1);
        public static bool operator ==(Vector2 a, Vector2 b) => a.X == b.X && a.Y == b.Y;
        public static bool operator !=(Vector2 a, Vector2 b) => !(a == b);
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Vector3 {
        public float X, Y, Z;
        public Vector3(float v) { X = v; Y = v; Z = v; }
        public Vector3(float x, float y, float z) { X = x; Y = y; Z = z; }
        public Vector3(Vector2 v, float z) { X = v.X; Y = v.Y; Z = z; }
        public static readonly Vector3 Zero = new(0, 0, 0);
        public static readonly Vector3 One = new(1, 1, 1);
        public static readonly Vector3 UnitY = new(0, 1, 0);
        public static bool operator ==(Vector3 a, Vector3 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
        public static Vector3 TransformCoordinate(Vector3 c, Matrix m) {
            float w = c.X * m.M14 + c.Y * m.M24 + c.Z * m.M34 + m.M44;
            if (Math.Abs(w) < 1e-6f) w = 1f;
            return new Vector3(
                (c.X * m.M11 + c.Y * m.M21 + c.Z * m.M31 + m.M41) / w,
                (c.X * m.M12 + c.Y * m.M22 + c.Z * m.M32 + m.M42) / w,
                (c.X * m.M13 + c.Y * m.M23 + c.Z * m.M33 + m.M43) / w);
        }
        public static Vector3 TransformNormal(Vector3 n, Matrix m) => new(
            n.X * m.M11 + n.Y * m.M21 + n.Z * m.M31,
            n.X * m.M12 + n.Y * m.M22 + n.Z * m.M32,
            n.X * m.M13 + n.Y * m.M23 + n.Z * m.M33);
        public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3 operator *(Vector3 a, float s) => new(a.X * s, a.Y * s, a.Z * s);
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Vector4 {
        public float X, Y, Z, W;
        public Vector4(float x, float y, float z, float w) { X = x; Y = y; Z = z; W = w; }
        public Vector4(Vector3 v, float w) { X = v.X; Y = v.Y; Z = v.Z; W = w; }
        public static bool operator ==(Vector4 a, Vector4 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
        public static bool operator !=(Vector4 a, Vector4 b) => !(a == b);
    }

    public struct ColorBGRA {
        public byte B, G, R, A;
        public ColorBGRA(byte r, byte g, byte b, byte a) { R = r; G = g; B = b; A = a; }
        public static implicit operator int(ColorBGRA c) => (c.A << 24) | (c.R << 16) | (c.G << 8) | c.B;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Color4 {
        public float Red, Green, Blue, Alpha;
        public Color4(float r, float g, float b, float a) { Red = r; Green = g; Blue = b; Alpha = a; }
        public Color4(float r, float g, float b) { Red = r; Green = g; Blue = b; Alpha = 1f; }
        public int ToArgb() => ToBgra();
        public Color4(int argb) {
            Alpha = ((argb >> 24) & 0xFF) / 255f;
            Red = ((argb >> 16) & 0xFF) / 255f;
            Green = ((argb >> 8) & 0xFF) / 255f;
            Blue = (argb & 0xFF) / 255f;
        }
        public static implicit operator Color4(System.Drawing.Color c) => new(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f);
        public static implicit operator Color4(SlimDX.Mathematics.Interop.RawColor4 r) => new(r.R, r.G, r.B, r.A);
        public static implicit operator SlimDX.Mathematics.Interop.RawColor4(Color4 c) => new(c.Red, c.Green, c.Blue, c.Alpha);
        public int ToBgra() => ((int)(Alpha * 255) << 24) | ((int)(Red * 255) << 16) | ((int)(Green * 255) << 8) | (int)(Blue * 255);
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Matrix {
        public float M11, M12, M13, M14;
        public float M21, M22, M23, M24;
        public float M31, M32, M33, M34;
        public float M41, M42, M43, M44;

        public static readonly Matrix Identity = new() { M11 = 1, M22 = 1, M33 = 1, M44 = 1 };

        public static Matrix Translation(float x, float y, float z) {
            var m = Identity; m.M41 = x; m.M42 = y; m.M43 = z; return m;
        }
        public static Matrix Translation(Vector3 v) => Translation(v.X, v.Y, v.Z);
        public static Matrix Scaling(float x, float y, float z) {
            var m = Identity; m.M11 = x; m.M22 = y; m.M33 = z; return m;
        }
        public static Matrix Scaling(Vector3 v) => Scaling(v.X, v.Y, v.Z);
        public static Matrix RotationX(float a) {
            var m = Identity; float c = MathF.Cos(a), s = MathF.Sin(a);
            m.M22 = c; m.M23 = s; m.M32 = -s; m.M33 = c; return m;
        }
        public static Matrix RotationY(float a) {
            var m = Identity; float c = MathF.Cos(a), s = MathF.Sin(a);
            m.M11 = c; m.M13 = -s; m.M31 = s; m.M33 = c; return m;
        }
        public static Matrix RotationZ(float a) {
            var m = Identity; float c = MathF.Cos(a), s = MathF.Sin(a);
            m.M11 = c; m.M12 = s; m.M21 = -s; m.M22 = c; return m;
        }
        public static Matrix LookAtLH(Vector3 eye, Vector3 target, Vector3 up) => Identity;
        public static Matrix PerspectiveFovLH(float fov, float aspect, float zn, float zf) => Identity;
        public static Matrix OrthoLH(float w, float h, float zn, float zf) => Identity;
        public static Matrix OrthoOffCenterLH(float l, float r, float b, float t, float zn, float zf) => Identity;

        public static Matrix operator *(Matrix a, Matrix b) => new() {
            M11 = a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
            M12 = a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
            M13 = a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
            M14 = a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,
            M21 = a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
            M22 = a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
            M23 = a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
            M24 = a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,
            M31 = a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
            M32 = a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
            M33 = a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
            M34 = a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,
            M41 = a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
            M42 = a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
            M43 = a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
            M44 = a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44,
        };

        public static implicit operator Matrix(Mathematics.Interop.RawMatrix r) => new() {
            M11 = r.M11, M12 = r.M12, M13 = r.M13, M14 = r.M14,
            M21 = r.M21, M22 = r.M22, M23 = r.M23, M24 = r.M24,
            M31 = r.M31, M32 = r.M32, M33 = r.M33, M34 = r.M34,
            M41 = r.M41, M42 = r.M42, M43 = r.M43, M44 = r.M44,
        };
    }

    public static class MathUtil {
        public static float DegreesToRadians(float deg) => deg * (MathF.PI / 180f);
        public static float RadiansToDegrees(float rad) => rad * (180f / MathF.PI);
    }
}

namespace SlimDX.Mathematics.Interop {
    [StructLayout(LayoutKind.Sequential)]
    public struct RawColor4 {
        public float R, G, B, A;
        public RawColor4(float r, float g, float b, float a) { R = r; G = g; B = b; A = a; }
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct RawColorBGRA {
        public byte B, G, R, A;
        public RawColorBGRA(byte b, byte g, byte r, byte a) { B = b; G = g; R = r; A = a; }
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct RawMatrix {
        public float M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct RawViewport {
        public int X, Y, Width, Height;
        public float MinDepth, MaxDepth;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct RawRectangle {
        public int Left, Top, Right, Bottom;
    }
}

namespace SlimDX.Multimedia {
    public class WaveFormat : WaveFormatClass {
        public WaveFormat() { }
        public WaveFormat(int rate, int bits, int channels) {
            SampleRate = rate; BitsPerSample = bits; Channels = channels;
            BlockAlign = channels * (bits / 8);
            AverageBytesPerSecond = rate * BlockAlign;
        }
        public static WaveFormat CreateCustomFormat(WaveFormatEncoding tag, int sampleRate, int channels, int averageBytesPerSecond, int blockAlign, int bitsPerSample) =>
            new(sampleRate, bitsPerSample, channels) { Encoding = tag, AverageBytesPerSecond = averageBytesPerSecond, BlockAlign = blockAlign };
    }
}

namespace SlimDX.Direct3D9 {
    public enum Format {
        Unknown = 0, Oem102 = 86, AbntC1 = 115, AbntC2 = 126, R8G8B8 = 20, A8R8G8B8 = 21, X8R8G8B8 = 22, R5G6B5 = 23,
        X1R5G5B5 = 24, A1R5G5B5 = 25, A4R4G4B4 = 26, A8 = 28, A8B8G8R8 = 32,
        X8B8G8R8 = 33, D16 = 80, D24S8 = 75, D24X8 = 77, D32 = 71,
        Dxt1 = 0x31545844, Dxt2 = 0x32545844, Dxt3 = 0x33545844, Dxt4 = 0x34545844, Dxt5 = 0x35545844,
    }
    public enum Pool { Default = 0, Managed = 1, SystemMemory = 2, Scratch = 3 }
    [Flags] public enum Usage { None = 0, RenderTarget = 1, DepthStencil = 2, Dynamic = 512, WriteOnly = 8, SoftwareProcessing = 16 }
    [Flags] public enum LockFlags { None = 0, ReadOnly = 16, Discard = 8192, NoOverwrite = 4096 }
    public enum PrimitiveType { PointList = 1, LineList = 2, LineStrip = 3, TriangleList = 4, TriangleStrip = 5, TriangleFan = 6 }
    [Flags] public enum ClearFlags { Target = 1, ZBuffer = 2, Stencil = 4 }
    public struct Viewport {
        public int X, Y, Width, Height;
        public float MinZ, MaxZ;
        public Viewport(int x, int y, int width, int height, float minZ = 0f, float maxZ = 1f) { X = x; Y = y; Width = width; Height = height; MinZ = minZ; MaxZ = maxZ; }
        public static implicit operator SlimDX.Mathematics.Interop.RawViewport(Viewport v) => new() { X = v.X, Y = v.Y, Width = v.Width, Height = v.Height, MinDepth = v.MinZ, MaxDepth = v.MaxZ };
        public static implicit operator Viewport(SlimDX.Mathematics.Interop.RawViewport v) => new(v.X, v.Y, v.Width, v.Height, v.MinDepth, v.MaxDepth);
    }
    public enum DeviceType { Hardware = 1, Reference = 2, Software = 3, NullReference = 4 }
    [Flags] public enum CreateFlags {
        HardwareVertexProcessing = 0x40, SoftwareVertexProcessing = 0x20, MixedVertexProcessing = 0x80,
        Multithreaded = 0x4, FpuPreserve = 0x2, PureDevice = 0x10, DisableDriverManagement = 0x100
    }
    public enum SwapEffect { Discard = 1, Flip = 2, Copy = 3, Overlay = 4, FlipEx = 5 }
    public enum MultisampleType { None = 0, NonMaskable = 1 }
    [Flags] public enum PresentInterval { Default = 0, One = 1, Two = 2, Three = 4, Four = 8, Immediate = unchecked((int)0x80000000) }
    [Flags] public enum PresentFlags { None = 0, LockableBackBuffer = 1, DiscardDepthStencil = 2, DeviceClip = 4, Video = 16 }
    public enum Filter { None = 1, Point = 2, Linear = 3, Triangle = 4, Box = 5, Default = -1 }
    public enum TextureFilter { None = 0, Point = 1, Linear = 2, Anisotropic = 3 }
    public enum Cull { None = 1, Clockwise = 2, Counterclockwise = 3 }
    public enum FillMode { Point = 1, Wireframe = 2, Solid = 3 }
    public enum Compare { Never = 1, Less = 2, Equal = 3, LessEqual = 4, Greater = 5, NotEqual = 6, GreaterEqual = 7, Always = 8 }
    public enum Blend { Zero = 1, One = 2, SourceColor = 3, InverseSourceColor = 4, SourceAlpha = 5, InverseSourceAlpha = 6, DestinationAlpha = 7, InverseDestinationAlpha = 8, DestinationColor = 9, InverseDestinationColor = 10, SourceAlphaSaturated = 11 }
    public enum BlendOperation { Add = 1, Subtract = 2, ReverseSubtract = 3, Minimum = 4, Maximum = 5 }
    public enum TextureOperation { Disable = 1, SelectArg1 = 2, SelectArg2 = 3, Modulate = 4, Modulate2X = 5, Add = 7, Subtract = 10 }
    public enum TextureArgument { Diffuse = 0, Current = 1, Texture = 2, TFactor = 3, Specular = 4, Temp = 5, Constant = 6 }
    public enum TextureAddress { Wrap = 1, Mirror = 2, Clamp = 3, Border = 4, MirrorOnce = 5 }
    public enum TransformState { World = 256, View = 2, Projection = 3 }
    [Flags] public enum VertexFormat {
        None = 0, Position = 2, PositionRhw = 4, Normal = 16, Diffuse = 64, Specular = 128,
        Texture0 = 0, Texture1 = 256, Texture2 = 512, TextureCountMask = 0xF00
    }
    public enum RenderState {
        ZEnable = 7, FillMode = 8, ZWriteEnable = 14, AlphaTestEnable = 15, LastPixel = 16,
        SourceBlend = 19, DestinationBlend = 20, CullMode = 22, ZFunc = 23, AlphaRef = 24,
        AlphaFunc = 25, DitherEnable = 26, AlphaBlendEnable = 27, FogEnable = 28,
        SpecularEnable = 29, StencilEnable = 52, TextureFactor = 60, Lighting = 137,
        ColorVertex = 141, LocalViewer = 142, NormalizeNormals = 143,
        BlendOperation = 171, ScissorTestEnable = 174, SeparateAlphaBlendEnable = 206,
        SourceBlendAlpha = 207, DestinationBlendAlpha = 208, BlendOperationAlpha = 209,
        AntialiasedLineEnable = 176,
        MultisampleAntialias = 161,
    }
    public enum TextureStage { ColorOperation = 1, ColorArg1 = 2, ColorArg2 = 3, AlphaOperation = 4, AlphaArg1 = 5, AlphaArg2 = 6 }
    public enum SamplerState { AddressU = 1, AddressV = 2, AddressW = 3, BorderColor = 4, MagFilter = 5, MinFilter = 6, MipFilter = 7, MaxAnisotropy = 10 }
    [Flags] public enum Caps { ReadScanline = 0x20000 }
    [Flags] public enum Caps2 { DynamicTextures = 0x20000000, FullScreenGamma = 0x20000 }
    [Flags] public enum DeviceCaps { HwRasterization = 0x80000, HwTransformAndLight = 0x10000, HWTransformAndLight = 0x10000, PureDevice = 0x100000 }
    [Flags] public enum TextureCaps { Alpha = 4, Pow2 = 2, SquareOnly = 32, NonPow2Conditional = 0x20000 }
    [Flags] public enum VertexFormatCaps { }
    [Flags] public enum TestCooperativeLevelResult { Ok = 0 }
    public static class ResultCode {
        public static readonly Result Ok = new(0);
        public static readonly Result Success = new(0);
        public static readonly Result DeviceLost = new(-2005530520);
        public static readonly Result DeviceNotReset = new(-2005530519);
        public static readonly Result WasStillDrawing = new(-2005532292);
    }
    public class Direct3D9Exception : SlimDXException {
        public Direct3D9Exception(string msg = "") : base(msg) { }
        public Direct3D9Exception(Result code) : base(code) { }
    }
    public enum DeclarationType { Float1 = 0, Float2 = 1, Float3 = 2, Float4 = 3, Color = 4, Ubyte4 = 5, Short2 = 6, Short4 = 7, UByte4N = 8, Short2N = 9, Short4N = 10 }
    public enum DeclarationMethod { Default = 0 }
    public enum DeclarationUsage { Position = 0, BlendWeight = 1, BlendIndices = 2, Normal = 3, PointSize = 4, TextureCoordinate = 5, Tangent = 6, Binormal = 7, Color = 10, PositionTransformed = 9 }
    public enum ImageFileFormat { Bmp = 0, Jpg = 1, Tga = 2, Png = 3, Dds = 4, Ppm = 5, Dib = 6, Hdr = 7, Pfm = 8 }
    [Flags] public enum ResourceType { Surface = 1, Volume = 2, Texture = 3 }
    public enum BackBufferType { Mono = 0, Left = 1, Right = 2 }
    public enum ResourceManagement { }
    [Flags] public enum FontWeight { Normal = 400, Bold = 700 }
    public enum FontQuality { Default = 0, Antialiased = 4 }
    public enum FontPrecision { Default = 0 }
    public enum FontCharacterSet { Default = 1 }
    public enum FontPitchAndFamily { Default = 0 }

    public struct DisplayMode {
        public int Width, Height, RefreshRate;
        public Format Format;
    }

    public struct SurfaceDescription {
        public Format Format;
        public ResourceType Type;
        public Usage Usage;
        public Pool Pool;
        public MultisampleType MultiSampleType;
        public int MultiSampleQuality;
        public int Width;
        public int Height;
    }

    public struct ImageInformation {
        public int Width, Height, Depth, MipLevels;
        public Format Format;
        public ResourceType ResourceType;
        public ImageFileFormat ImageFileFormat;
        public static ImageInformation FromMemory(byte[] data) {
            try {
                using var info = SKCodec.Create(new MemoryStream(data));
                if (info != null) {
                    return new ImageInformation {
                        Width = info.Info.Width, Height = info.Info.Height,
                        Format = Format.A8R8G8B8, MipLevels = 1, ResourceType = ResourceType.Texture
                    };
                }
            } catch { }
            return new ImageInformation { Width = 1, Height = 1, Format = Format.A8R8G8B8, MipLevels = 1, ResourceType = ResourceType.Texture };
        }
        public static ImageInformation FromFile(string filename) {
            return FromMemory(File.ReadAllBytes(filename));
        }
    }

    public class PresentParameters {
        public int BackBufferWidth, BackBufferHeight;
        public Format BackBufferFormat = Format.A8R8G8B8;
        public int BackBufferCount = 1;
        public MultisampleType MultiSampleType;
        public MultisampleType Multisample { get => MultiSampleType; set => MultiSampleType = value; }
        public int MultiSampleQuality;
        public int MultisampleQuality { get => MultiSampleQuality; set => MultiSampleQuality = value; }
        public SwapEffect SwapEffect = SwapEffect.Discard;
        public IntPtr DeviceWindowHandle;
        public bool Windowed = true;
        public bool EnableAutoDepthStencil;
        public Format AutoDepthStencilFormat;
        public PresentFlags PresentFlags;
        public int FullScreenRefreshRateInHz;
        public int FullScreenRefreshRateInHertz { get => FullScreenRefreshRateInHz; set => FullScreenRefreshRateInHz = value; }
        public PresentInterval PresentationInterval;
        public PresentParameters() { }
        public PresentParameters(int w, int h) {
            BackBufferWidth = w; BackBufferHeight = h; BackBufferFormat = Format.A8R8G8B8;
            BackBufferCount = 1; Windowed = true; SwapEffect = SwapEffect.Discard;
        }
        public PresentParameters Clone() => (PresentParameters)MemberwiseClone();
    }

    public struct Capabilities {
        public DeviceType DeviceType;
        public int AdapterOrdinal;
        public Caps Caps;
        public Caps2 Caps2;
        public DeviceCaps DeviceCaps;
        public TextureCaps TextureCaps;
        public int MaxTextureWidth;
        public int MaxTextureHeight;
        public int MaxPrimitiveCount;
        public int MaxVertexIndex;
        public int MaxSimultaneousTextures;
        public int MaxTextureBlendStages;
        public int MaxStreams;
        public int MaxActiveLights;
        public Version VertexShaderVersion;
        public Version PixelShaderVersion;
        public static Capabilities Default => new() {
            DeviceType = DeviceType.Hardware,
            MaxTextureWidth = 4096, MaxTextureHeight = 4096,
            MaxPrimitiveCount = 65536, MaxVertexIndex = 65536,
            MaxSimultaneousTextures = 8, MaxTextureBlendStages = 8,
            TextureCaps = TextureCaps.Alpha
        };
    }

    public class AdapterInformation {
        public int Adapter => 0;
        public DisplayMode CurrentDisplayMode => new() { Width = 1280, Height = 720, RefreshRate = 60, Format = Format.X8R8G8B8 };
        public AdapterDetails Details => new();
        public List<DisplayMode> GetDisplayModes(Format fmt) => new() { CurrentDisplayMode };
    }

    public class AdapterDetails {
        public string Driver = "webgl2";
        public string Description = "WebGL2 / OpenGL ES 3.0";
        public string DeviceName = "WebGL2";
        public int VendorId;
        public int DeviceId;
    }

    public class Direct3D : ComObject {
        public int AdapterCount => 1;
        public AdapterCollection Adapters { get; } = new();
        public IntPtr GetAdapterMonitor(int adapter) => new(1);
        public DisplayMode GetAdapterDisplayMode(int adapter) => new() { Width = 1280, Height = 720, RefreshRate = 60, Format = Format.X8R8G8B8 };
        public Capabilities GetDeviceCaps(int adapter, DeviceType type) => Capabilities.Default;
        public bool CheckDeviceType(int adapter, DeviceType devType, Format adapterFmt, Format backFmt, bool windowed) => true;
        public bool CheckDeviceFormat(int adapter, DeviceType devType, Format adapterFmt, Usage usage, ResourceType resType, Format checkFmt) => true;
        public bool CheckDepthStencilMatch(int adapter, DeviceType devType, Format adapterFmt, Format rtFmt, Format dsFmt) => true;
        public bool CheckDeviceMultisampleType(int adapter, DeviceType devType, Format surfFmt, bool windowed, MultisampleType msType, out int quality) { quality = 0; return msType == MultisampleType.None; }
    }

    public class Direct3DEx : Direct3D { }

    public class AdapterCollection : List<AdapterInformation> {
        public AdapterCollection() { Add(new AdapterInformation()); }
    }

    public class BaseTexture : ComObject {
        internal uint GlTexture { get; set; }
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public int LevelCount => 1;
    }

    public class Surface : ComObject {
        public SurfaceDescription Description { get; internal set; }
        public DataRectangle LockRectangle(LockFlags flags) => new(IntPtr.Zero, 0);
        public void UnlockRectangle() { }
        public static void FromSurface(Surface dest, Surface src) { }
        public static void FromSurface(Surface dest, SlimDX.Mathematics.Interop.RawRectangle? destRect, Surface src, SlimDX.Mathematics.Interop.RawRectangle? srcRect, Filter filter, int colorKey) { }
        public static Result FromSurface(Surface dest, Surface src, Filter filter, int colorKey) => Result.Ok;
        public static void ToFile(Surface surface, string filename, ImageFileFormat format) { }
        public static Surface CreateOffscreenPlain(Device device, int width, int height, Format format, Pool pool) => new() { Description = new SurfaceDescription { Width = width, Height = height, Format = format, Pool = pool } };
    }

    public class Texture : BaseTexture {
        internal byte[]? _cpuPixels; // RGBA8888
        private IntPtr _lockedPtr;

        public Texture(Device device, int width, int height, int levelCount, Usage usage, Format format, Pool pool) {
            Width = Math.Max(1, width);
            Height = Math.Max(1, height);
            _cpuPixels = new byte[Width * Height * 4];
            if (WebGL2Bridge.Initialized) {
                GlTexture = WebGL2Bridge.CreateTextureRgba(Width, Height, IntPtr.Zero);
            }
        }

        internal Texture(int width, int height, byte[] rgba) {
            Width = Math.Max(1, width);
            Height = Math.Max(1, height);
            _cpuPixels = rgba;
            Upload();
            if (GlTexture != 0) _cpuPixels = null;
        }

        internal Texture(int width, int height, uint glTex) {
            Width = Math.Max(1, width);
            Height = Math.Max(1, height);
            GlTexture = glTex;
        }

        internal unsafe void Upload() {
            if (_cpuPixels == null || !WebGL2Bridge.Initialized) return;
            fixed (byte* p = _cpuPixels) {
                if (GlTexture == 0) {
                    GlTexture = WebGL2Bridge.CreateTextureRgba(Width, Height, (IntPtr)p);
                } else {
                    WebGL2Bridge.UpdateTextureRgba(GlTexture, Width, Height, (IntPtr)p);
                }
            }
        }

        public SurfaceDescription GetLevelDescription(int level) => new() {
            Width = Width, Height = Height, Format = Format.A8R8G8B8, Type = ResourceType.Texture
        };

        public Surface GetSurfaceLevel(int level) => new() {
            Description = GetLevelDescription(level)
        };

        public unsafe DataRectangle LockRectangle(int level, LockFlags flags) {
            _cpuPixels ??= new byte[Width * Height * 4];
            var h = GCHandle.Alloc(_cpuPixels, GCHandleType.Pinned);
            _lockedPtr = h.AddrOfPinnedObject();
            _pinnedHandle = h;
            return new DataRectangle(_lockedPtr, Width * 4, _cpuPixels.Length);
        }

        public DataRectangle LockRectangle(int level, LockFlags flags, out DataStream stream) {
            var dr = LockRectangle(level, flags);
            stream = new DataStream(_cpuPixels!.Length, true, true);
            return dr;
        }

        private GCHandle _pinnedHandle;

        public void UnlockRectangle(int level) {
            if (_pinnedHandle.IsAllocated) {
                _pinnedHandle.Free();
                _pinnedHandle = default;
            }
            Upload();
            if (GlTexture != 0) _cpuPixels = null;
        }

        public static unsafe Texture FromMemory(Device device, byte[] buffer, int width, int height, int mipLevels, Usage usage, Format format, Pool pool, Filter filter, Filter mipFilter, int colorKey, out ImageInformation imageInfo) {
            using var decoded = SKBitmap.Decode(buffer);
            if (decoded != null && decoded.Width > 0 && decoded.Height > 0) {
                int origW = decoded.Width, origH = decoded.Height;
                int maxDim = 4096;
                SKBitmap? scaled = null;
                SKBitmap src = decoded;
                if (origW > maxDim || origH > maxDim) {
                    float scale = Math.Min((float)maxDim / origW, (float)maxDim / origH);
                    int nw = Math.Max(1, (int)(origW * scale));
                    int nh = Math.Max(1, (int)(origH * scale));
                    scaled = decoded.Resize(new SKImageInfo(nw, nh, SKColorType.Rgba8888, SKAlphaType.Unpremul), SKFilterQuality.Medium);
                    if (scaled != null) src = scaled;
                }
                try {
                    int w = src.Width, h = src.Height;
                    using var rgba = (src.ColorType == SKColorType.Rgba8888 && src.AlphaType == SKAlphaType.Unpremul)
                        ? null
                        : new SKBitmap(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
                    SKBitmap finalBmp = src;
                    if (rgba != null) {
                        if (!src.CopyTo(rgba, SKColorType.Rgba8888)) {
                            using var c = new SKCanvas(rgba);
                            c.DrawBitmap(src, 0, 0);
                        }
                        finalBmp = rgba;
                    }
                    IntPtr ptr = finalBmp.GetPixels();
                    if (colorKey != 0 && ptr != IntPtr.Zero) {
                        byte kr = (byte)((colorKey >> 16) & 0xFF);
                        byte kg = (byte)((colorKey >> 8) & 0xFF);
                        byte kb = (byte)(colorKey & 0xFF);
                        byte* p = (byte*)ptr;
                        int len = w * h * 4;
                        for (int i = 0; i < len; i += 4) {
                            if (p[i] == kr && p[i + 1] == kg && p[i + 2] == kb) p[i + 3] = 0;
                        }
                    }
                    imageInfo = new ImageInformation { Width = origW, Height = origH, Format = Format.A8R8G8B8, MipLevels = 1, ResourceType = ResourceType.Texture };
                    if (WebGL2Bridge.Initialized && ptr != IntPtr.Zero) {
                        uint glTex = WebGL2Bridge.CreateTextureRgba(w, h, ptr);
                        return new Texture(w, h, glTex);
                    }
                    return new Texture(1, 1, new byte[4]);
                } finally {
                    scaled?.Dispose();
                }
            }
            imageInfo = new ImageInformation { Width = 1, Height = 1, Format = Format.A8R8G8B8, MipLevels = 1, ResourceType = ResourceType.Texture };
            return new Texture(1, 1, new byte[4]);
        }

        public static Texture FromMemory(Device device, byte[] buffer, int width, int height, int mipLevels, Usage usage, Format format, Pool pool, Filter filter, Filter mipFilter, int colorKey)
            => FromMemory(device, buffer, width, height, mipLevels, usage, format, pool, filter, mipFilter, colorKey, out _);

        public static Texture FromStream(Device device, Stream stream, int sizeInBytes, int width, int height, int mipLevels, Usage usage, Format format, Pool pool, Filter filter, Filter mipFilter, int colorKey, out ImageInformation imageInfo) {
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return FromMemory(device, ms.ToArray(), width, height, mipLevels, usage, format, pool, filter, mipFilter, colorKey, out imageInfo);
        }

        public static Texture FromStream(Device device, Stream stream, int width, int height, int mipLevels, Usage usage, Format format, Pool pool, Filter filter, Filter mipFilter, int colorKey) {
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return FromMemory(device, ms.ToArray(), width, height, mipLevels, usage, format, pool, filter, mipFilter, colorKey, out _);
        }

        public static Texture FromFile(Device device, string filename, int width, int height, int mipLevels, Usage usage, Format format, Pool pool, Filter filter, Filter mipFilter, int colorKey, out ImageInformation imageInfo) {
            var bytes = File.ReadAllBytes(filename);
            return FromMemory(device, bytes, width, height, mipLevels, usage, format, pool, filter, mipFilter, colorKey, out imageInfo);
        }

        public static Texture FromFile(Device device, string filename) {
            var bytes = File.ReadAllBytes(filename);
            return FromMemory(device, bytes, 0, 0, 1, Usage.None, Format.A8R8G8B8, Pool.Managed, Filter.Linear, Filter.Linear, 0, out _);
        }

        public static void ToStream(BaseTexture texture, Stream stream, ImageFileFormat format) { }

        protected override void Dispose(bool disposing) {
            if (_pinnedHandle.IsAllocated) { _pinnedHandle.Free(); _pinnedHandle = default; }
            if (GlTexture != 0) {
                WebGL2Bridge.DeleteTexture(GlTexture);
                GlTexture = 0;
            }
            _cpuPixels = null;
            base.Dispose(disposing);
        }
    }

    public struct VertexElement {
        public short Stream, Offset;
        public DeclarationType Type;
        public DeclarationMethod Method;
        public DeclarationUsage Usage;
        public byte UsageIndex;
        public static readonly VertexElement VertexDeclarationEnd = new() { Stream = 255, Type = DeclarationType.Float1 };
        public VertexElement(short stream, short offset, DeclarationType type, DeclarationMethod method, DeclarationUsage usage, byte usageIndex) {
            Stream = stream; Offset = offset; Type = type; Method = method; Usage = usage; UsageIndex = usageIndex;
        }
    }

    public class VertexDeclaration : ComObject {
        public VertexDeclaration(Device device, VertexElement[] elements) { }
    }

    [Flags] public enum Issue { End = 1, Begin = 2 }
    public enum QueryType { Event = 8, Occlusion = 9, Timestamp = 10 }
    public class Query : ComObject {
        public Query(Device device, QueryType type) { }
        public void Issue(int flags) { }
        public void Issue(Issue flags) { }
        public bool GetData<T>(out T data, bool flush) where T : struct { data = default; return true; }
        public bool GetData<T>(out T data) where T : struct { data = default; return true; }
        public T GetData<T>(bool flush) where T : struct => default;
    }

    public class VertexBuffer : ComObject {
        public VertexBuffer(Device device, int sizeInBytes, Usage usage, VertexFormat fvf, Pool pool) { }
    }

    public class Device : ComObject {
        private BaseTexture? _currentTex;
        private int _blendMode; // 0=alpha, 1=add, 2=sub, 3=mul, 4=screen, 5=opaque
        private bool _alphaBlend = true;
        private Blend _srcBlend = Blend.SourceAlpha;
        private Blend _dstBlend = Blend.InverseSourceAlpha;
        private BlendOperation _blendOp = BlendOperation.Add;
        private int _linearFilter = 1;
        public VertexFormat VertexFormat { get; set; }
        public SlimDX.Mathematics.Interop.RawViewport Viewport { get; set; } = new() { Width = 1280, Height = 720 };
        public Capabilities Capabilities => Capabilities.Default;
        public Result TestCooperativeLevel() => Result.Ok;
        public bool ShowCursor { get; set; }
        public object? Tag { get; set; }

        public Device(Direct3D d3d, int adapter, DeviceType type, IntPtr hwnd, CreateFlags flags, params PresentParameters[] pp) { }

        public Result BeginScene() => Result.Ok;
        public Result EndScene() { WebGL2Bridge.EndFrame(); return Result.Ok; }
        public Result Present() { WebGL2Bridge.EndFrame(); return Result.Ok; }
        public Result Present(IntPtr destWindow) => Present();
        public Result Reset(params PresentParameters[] pp) => Result.Ok;
        public Result Clear(ClearFlags flags, SlimDX.Mathematics.Interop.RawColorBGRA color, float zdepth, int stencil) {
            WebGL2Bridge.Clear(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
            return Result.Ok;
        }
        public Result Clear(ClearFlags flags, Color4 color, float zdepth, int stencil) {
            WebGL2Bridge.Clear(color.Red, color.Green, color.Blue, color.Alpha);
            return Result.Ok;
        }
        public Result Clear(ClearFlags flags, int color, float zdepth, int stencil) {
            WebGL2Bridge.Clear(((color >> 16) & 0xFF) / 255f, ((color >> 8) & 0xFF) / 255f, (color & 0xFF) / 255f, ((color >> 24) & 0xFF) / 255f);
            return Result.Ok;
        }

        public Result SetTexture(int stage, BaseTexture? texture) {
            if (stage == 0) _currentTex = texture;
            return Result.Ok;
        }

        public Result SetTextureStageState(int stage, TextureStage state, int value) => Result.Ok;
        public Result SetTextureStageState(int stage, TextureStage state, TextureOperation value) => Result.Ok;
        public Result SetTextureStageState(int stage, TextureStage state, TextureArgument value) => Result.Ok;

        public Result SetSamplerState(int sampler, SamplerState state, int value) {
            if (sampler == 0 && (state == SamplerState.MagFilter || state == SamplerState.MinFilter)) {
                _linearFilter = value == (int)TextureFilter.Point ? 0 : 1;
            }
            return Result.Ok;
        }
        public Result SetSamplerState(int sampler, SamplerState state, TextureFilter value) => SetSamplerState(sampler, state, (int)value);
        public Result SetSamplerState(int sampler, SamplerState state, TextureAddress value) => Result.Ok;

        private void UpdateBlendMode() {
            if (!_alphaBlend) { _blendMode = 5; }
            else if (_blendOp == BlendOperation.ReverseSubtract) { _blendMode = 2; }
            else if (_srcBlend == Blend.SourceAlpha && _dstBlend == Blend.One) { _blendMode = 1; }
            else if (_srcBlend == Blend.Zero && _dstBlend == Blend.SourceColor) { _blendMode = 3; }
            else if (_srcBlend == Blend.One && _dstBlend == Blend.InverseSourceColor) { _blendMode = 4; }
            else { _blendMode = 0; }
            WebGL2Bridge.SetBlend(_blendMode);
        }

        public Result SetRenderState<T>(RenderState state, T value) { if (value is bool b) return SetRenderState(state, b); if (value is int i) return SetRenderState(state, i); return Result.Ok; }
        public Result SetRenderState(RenderState state, bool value) {
            if (state == RenderState.AlphaBlendEnable) { _alphaBlend = value; UpdateBlendMode(); }
            return Result.Ok;
        }
        public Result SetRenderState(RenderState state, int value) {
            switch (state) {
                case RenderState.AlphaBlendEnable: _alphaBlend = value != 0; UpdateBlendMode(); break;
                case RenderState.SourceBlend: _srcBlend = (Blend)value; UpdateBlendMode(); break;
                case RenderState.DestinationBlend: _dstBlend = (Blend)value; UpdateBlendMode(); break;
                case RenderState.BlendOperation: _blendOp = (BlendOperation)value; UpdateBlendMode(); break;
            }
            return Result.Ok;
        }
        public Result SetRenderState(RenderState state, Blend value) => SetRenderState(state, (int)value);
        public Result SetRenderState(RenderState state, BlendOperation value) => SetRenderState(state, (int)value);
        public Result SetRenderState(RenderState state, Cull value) => Result.Ok;
        public Result SetRenderState(RenderState state, Compare value) => Result.Ok;
        public Result SetRenderState(RenderState state, FillMode value) => Result.Ok;

        public Result SetTransform(TransformState state, Matrix matrix) => Result.Ok;
        public Result SetRenderTarget(int index, Surface? surface) => Result.Ok;
        public Surface GetRenderTarget(int index) => new();
        public Surface GetBackBuffer(int swapChain, int backBuffer) => new();
        public Surface GetBackBuffer(int swapChain, int backBuffer, BackBufferType type) => new();
        public Result UpdateSurface(Surface src, System.Drawing.Rectangle? srcRect, Surface dst, System.Drawing.Point? destPt) => Result.Ok;
        public Result StretchRectangle(Surface src, Surface dst, TextureFilter filter) => Result.Ok;
        public Result StretchRectangle(Surface src, SlimDX.Mathematics.Interop.RawRectangle? srcRect, Surface dst, SlimDX.Mathematics.Interop.RawRectangle? dstRect, TextureFilter filter) => Result.Ok;
        public bool CheckDeviceFormat(int adapter, DeviceType type, Format afmt, Usage usage, ResourceType rtype, Format cfmt) => true;

        // Fast direct quad submission from FDK19's CTexture (TransformedColoredTexturedVertex layout:
        // float X, Y, Z, Rhw; int Color; float U, V  => 28 bytes!)
        public Result DrawUserPrimitives<T>(PrimitiveType primitiveType, int startIndex, int primitiveCount, T[] data) where T : struct {
            return DrawUserPrimitives(primitiveType, primitiveCount, data);
        }

        public unsafe Result DrawUserPrimitives<T>(PrimitiveType primitiveType, int primitiveCount, T[] data) where T : struct {
            if (data == null || data.Length < 4 || primitiveType != PrimitiveType.TriangleStrip) return Result.Ok;
            int stride = Marshal.SizeOf<T>();
            if (stride == 28) {
                var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
                try {
                    byte* p = (byte*)handle.AddrOfPinnedObject();
                    // Read 4 vertices: TL(0), TR(1), BL(2), BR(3)
                    float x0 = *(float*)(p + 0),  y0 = *(float*)(p + 4);  int c0 = *(int*)(p + 16); float u0 = *(float*)(p + 20), v0 = *(float*)(p + 24);
                    float x1 = *(float*)(p + 28), y1 = *(float*)(p + 32);                           float u1 = *(float*)(p + 48), v1 = *(float*)(p + 52);
                    float x2 = *(float*)(p + 56), y2 = *(float*)(p + 60);                           float u2 = *(float*)(p + 76), v2 = *(float*)(p + 80);
                    float x3 = *(float*)(p + 84), y3 = *(float*)(p + 88);                           float u3 = *(float*)(p + 104), v3 = *(float*)(p + 108);

                    float a = ((c0 >> 24) & 0xFF) / 255f;
                    float r = ((c0 >> 16) & 0xFF) / 255f;
                    float g = ((c0 >> 8) & 0xFF) / 255f;
                    float b = (c0 & 0xFF) / 255f;

                    uint glTex = _currentTex?.GlTexture ?? 0;
                    int useTex = glTex != 0 ? 1 : 0;
                    float* q = stackalloc float[20];
                    q[0]  = x0; q[1]  = y0; q[2]  = u0; q[3]  = v0;
                    q[4]  = x1; q[5]  = y1; q[6]  = u1; q[7]  = v1;
                    q[8]  = x2; q[9]  = y2; q[10] = u2; q[11] = v2;
                    q[12] = x3; q[13] = y3; q[14] = u3; q[15] = v3;
                    q[16] = r;  q[17] = g;  q[18] = b;  q[19] = a;
                    WebGL2Bridge.DrawQuadPtr(glTex, useTex, _linearFilter, q);
                } finally {
                    handle.Free();
                }
            }
            return Result.Ok;
        }
    }

    public class DeviceEx : Device {
        public DeviceEx(Direct3D d3d, int adapter, DeviceType type, IntPtr hwnd, CreateFlags flags, params PresentParameters[] pp)
            : base(d3d, adapter, type, hwnd, flags, pp) { }
    }
}

namespace SlimDX.DirectInput {
    public enum Key {
        Unknown = 0, Oem102 = 86, AbntC1 = 115, AbntC2 = 126, Escape = 1, D1 = 2, D2 = 3, D3 = 4, D4 = 5, D5 = 6, D6 = 7, D7 = 8, D8 = 9, D9 = 10, D0 = 11,
        Minus = 12, Equals = 13, Back = 14, Tab = 15, Q = 16, W = 17, E = 18, R = 19, T = 20, Y = 21, U = 22, I = 23, O = 24, P = 25,
        LeftBracket = 26, RightBracket = 27, Return = 28, LeftControl = 29, A = 30, S = 31, D = 32, F = 33, G = 34, H = 35, J = 36, K = 37, L = 38,
        Semicolon = 39, Apostrophe = 40, Grave = 41, LeftShift = 42, Backslash = 43, Z = 44, X = 45, C = 46, V = 47, B = 48, N = 49, M = 50,
        Comma = 51, Period = 52, Slash = 53, RightShift = 54, Multiply = 55, LeftAlt = 56, Space = 57, Capital = 58,
        F1 = 59, F2 = 60, F3 = 61, F4 = 62, F5 = 63, F6 = 64, F7 = 65, F8 = 66, F9 = 67, F10 = 68, NumberLock = 69, ScrollLock = 70,
        NumberPad7 = 71, NumberPad8 = 72, NumberPad9 = 73, Subtract = 74, NumberPad4 = 75, NumberPad5 = 76, NumberPad6 = 77, Add = 78,
        NumberPad1 = 79, NumberPad2 = 80, NumberPad3 = 81, NumberPad0 = 82, Decimal = 83, F11 = 87, F12 = 88,
        F13 = 100, F14 = 101, F15 = 102, Kana = 112, Convert = 121, NoConvert = 123, Yen = 125,
        NumberPadEquals = 141, PreviousTrack = 144, AT = 145, Colon = 146, Underline = 147, Kanji = 148, Stop = 149, AX = 150, Unlabeled = 151,
        NextTrack = 153, NumberPadEnter = 156, RightControl = 157, Mute = 160, Calculator = 161, PlayPause = 162, MediaStop = 164,
        VolumeDown = 174, VolumeUp = 176, WebHome = 178, NumberPadComma = 179, Divide = 181, PrintScreen = 183, RightAlt = 184, Pause = 197,
        Home = 199, Up = 200, PageUp = 201, Left = 203, LeftArrow = 203, Right = 205, RightArrow = 205, End = 207, Down = 208, PageDown = 209, Insert = 210, Delete = 211,
        LeftWindowsKey = 219, RightWindowsKey = 220, Applications = 221, Power = 222, Sleep = 223, Wake = 227,
        WebSearch = 229, WebFavorites = 230, WebRefresh = 231, WebStop = 232, WebForward = 233, WebBack = 234, MyComputer = 235, Mail = 236, MediaSelect = 237
    }

    public enum DeviceClass { All = 0, GameControl = 4 }
    public enum DeviceEnumerationFlags { AllDevices = 0, AttachedOnly = 1 }
    [Flags] public enum CooperativeLevel { Exclusive = 1, NonExclusive = 2, Foreground = 4, Background = 8, NoWinKey = 16 }
    public enum JoystickOffset { X = 0, Y = 4, Z = 8, RotationX = 12, RotationY = 16, RotationZ = 20, Buttons0 = 48, Buttons31 = 79, PointOfViewControllers0 = 32, PointOfViewControllers1 = 36, PointOfViewControllers2 = 40, PointOfViewControllers3 = 44 }
    public enum MouseOffset { X = 0, Y = 4, Z = 8, Buttons0 = 12, Buttons1 = 13, Buttons2 = 14, Buttons3 = 15, Buttons4 = 16, Buttons5 = 17, Buttons6 = 18, Buttons7 = 19 }

    public class DeviceInstance {
        public Guid InstanceGuid { get; set; }
        public Guid ProductGuid { get; set; }
        public string InstanceName { get; set; } = "";
        public string ProductName { get; set; } = "";
    }

    public class DirectInput : IDisposable {
        public List<DeviceInstance> GetDevices(DeviceClass deviceClass, DeviceEnumerationFlags flags) => new();
        public void Dispose() { }
    }

    public struct KeyboardUpdate {
        public Key Key;
        public int Value;
        public int Timestamp;
        public int Sequence;
        public bool IsPressed => (Value & 0x80) != 0;
        public bool IsReleased => (Value & 0x80) == 0;
    }

    public struct JoystickUpdate {
        public JoystickOffset Offset;
        public int Value;
        public int Timestamp;
        public int Sequence;
    }

    public struct MouseUpdate {
        public MouseOffset Offset;
        public int Value;
        public int Timestamp;
        public int Sequence;
    }

    public class DeviceProperties {
        public int BufferSize { get; set; } = 32;
    }

    public class InputDevice : IDisposable {
        public DeviceProperties Properties { get; } = new();
        public void SetCooperativeLevel(IntPtr hwnd, CooperativeLevel flags) { }
        public void Acquire() { }
        public void Unacquire() { }
        public void Poll() { }
        public void Dispose() { }
    }

    public class KeyboardState {
        public List<Key> PressedKeys { get; } = new();
        public List<Key> AllKeys => PressedKeys;
        public bool IsPressed(Key key) => PressedKeys.Contains(key);
    }

    public class Keyboard : InputDevice {
        public DeviceInstance Information { get; } = new() { InstanceName = "WebKeyboard", ProductName = "WebKeyboard" };
        public Keyboard(DirectInput di) { }
        public KeyboardUpdate[] GetBufferedData() => Array.Empty<KeyboardUpdate>();
        public KeyboardState GetCurrentState() => new();
    }

    [Flags] public enum DeviceObjectTypeFlags { All = 0, Axis = 1, AbsoluteAxis = 2, RelativeAxis = 4 }
    public class InputRange { public int Minimum, Maximum; public InputRange(int min, int max) { Minimum = min; Maximum = max; } }
    public class ObjectProperties { public InputRange Range { get; set; } = new(-1000, 1000); public int DeadZone { get; set; } }
    public class DeviceObjectId { public DeviceObjectTypeFlags Flags { get; set; } public int RawValue { get; set; } public static implicit operator DeviceObjectTypeFlags(DeviceObjectId id) => id.Flags; }
    public class DeviceObjectInstance { public DeviceObjectId ObjectId { get; set; } = new(); }
    public class JoystickState { public int X, Y, Z, RotationX, RotationY, RotationZ; public int[] PointOfViewControllers { get; } = new int[4]; public bool[] Buttons { get; } = new bool[32]; }
    public class Joystick : InputDevice {
        public DeviceInstance Information { get; } = new();
        public Joystick(DirectInput di, Guid instanceGuid) { }
        public JoystickUpdate[] GetBufferedData() => Array.Empty<JoystickUpdate>();
        public JoystickState GetCurrentState() => new();
        public IList<DeviceObjectInstance> GetObjects() => Array.Empty<DeviceObjectInstance>();
        public ObjectProperties GetObjectPropertiesById(DeviceObjectTypeFlags id) => new();
    }

    public class MouseState { public int X, Y, Z; public bool[] Buttons { get; } = new bool[8]; }
    public class Mouse : InputDevice {
        public DeviceInstance Information { get; } = new() { InstanceName = "WebMouse", ProductName = "WebMouse" };
        public Mouse(DirectInput di) { }
        public MouseUpdate[] GetBufferedData() => Array.Empty<MouseUpdate>();
        public MouseState GetCurrentState() => new();
    }
}

namespace SlimDX.DXGI {
    public enum Format {
        Unknown = 0, Oem102 = 86, AbntC1 = 115, AbntC2 = 126, R8G8B8A8_UNorm = 28, B8G8R8A8_UNorm = 87, R16G16B16A16_Float = 10,
        D24_UNorm_S8_UInt = 45, D32_Float = 40
    }
    public struct Rational {
        public int Numerator;
        public int Denominator;
        public Rational(int numerator, int denominator) { Numerator = numerator; Denominator = denominator; }
    }
}

namespace SlimDX.DirectSound {
    public enum CooperativeLevel { Normal = 1, Priority = 2, Exclusive = 3, WritePrimary = 4 }
    [Flags] public enum BufferFlags {
        None = 0, GlobalFocus = 0x8000, ControlVolume = 0x80, ControlPan = 0x40,
        ControlFrequency = 0x20, ControlPositionNotify = 0x100, Software = 0x10,
        Hardware = 0x8, GetCurrentPosition2 = 0x10000, StickyFocus = 0x4000, Defer = 0x40000
    }
    [Flags] public enum PlayFlags { None = 0, Looping = 1 }
    [Flags] public enum LockFlags { None = 0, FromWriteCursor = 1, EntireBuffer = 2 }
    public enum BufferStatus { None = 0, Playing = 1, BufferLost = 2, Looping = 4 }
    public class SoundBufferDescription {
        public BufferFlags Flags { get; set; }
        public int BufferBytes { get; set; }
        public SlimDX.Multimedia.WaveFormat Format { get; set; } = new();
    }
    public class SoundBuffer : IDisposable {
        public int CurrentPosition { get; set; }
        public int Volume { get; set; }
        public int Pan { get; set; }
        public int Frequency { get; set; }
        public int Status { get; set; }
        public void Play(int priority, PlayFlags flags) { }
        public void Stop() { }
        public void Write<T>(T[] data, int bufferOffset, LockFlags flags) where T : struct { }
        public void Write(byte[] data, int startIndex, int count, int bufferOffset, LockFlags flags) { }
        public void GetCurrentPosition(out int playCursor, out int writeCursor) { playCursor = 0; writeCursor = 0; }
        public void Dispose() { }
    }
    public class SecondarySoundBuffer : SoundBuffer {
        public SecondarySoundBuffer(DirectSound ds, SoundBufferDescription desc) { }
    }
    public class DirectSound : IDisposable {
        public void SetCooperativeLevel(IntPtr hwnd, CooperativeLevel level) { }
        public void Dispose() { }
    }
}
