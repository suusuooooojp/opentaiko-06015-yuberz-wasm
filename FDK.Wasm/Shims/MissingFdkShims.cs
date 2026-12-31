using System.Runtime.InteropServices;

namespace SharpDX.Multimedia {
    public enum WaveFormatEncoding {
        Unknown = 0, Pcm = 1, Adpcm = 2, IeeeFloat = 3, Extensible = unchecked((int)0xFFFE)
    }

    [Flags]
    public enum Speakers {
        None = 0, FrontLeft = 1, FrontRight = 2, Stereo = 3, Quad = 0x33, FivePointOne = 0x3F
    }

    public class WaveFormatClass {
        public WaveFormatEncoding Encoding { get; set; } = WaveFormatEncoding.Pcm;
        public int SampleRate { get; set; } = 44100;
        public int Channels { get; set; } = 2;
        public int BitsPerSample { get; set; } = 16;
        public int AverageBytesPerSecond { get; set; } = 176400;
        public int BlockAlign { get; set; } = 4;
        public int ExtraSize { get; set; }
    }

    public class WaveFormatExtensible : WaveFormat {
        public WaveFormatExtensible() { }
        public WaveFormatExtensible(int rate, int bits, int channels) : base(rate, bits, channels) { }
        public Guid GuidSubFormat { get; set; }
        public Speakers ChannelMask { get; set; }
    }

    public class SoundStream : Stream {
        public WaveFormatClass Format { get; } = new();
        public SoundStream(Stream stream) { }
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => 0;
        public override long Position { get; set; }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => 0;
        public override long Seek(long offset, SeekOrigin origin) => 0;
        public override void SetLength(long value) { }
        public override void Write(byte[] buffer, int offset, int count) { }
    }
}

namespace SharpDX.DirectInput {
    public static class ResultCode {
        public static readonly SharpDX.Result InputLost = new(unchecked((int)0x8007001E));
        public static readonly SharpDX.Result NotAcquired = new(unchecked((int)0x8007000C));
        public static readonly SharpDX.Result Ok = SharpDX.Result.Ok;
        public static readonly SharpDX.Result OtherApplicationHasPriority = new(unchecked((int)0x80070005));
    }
}
