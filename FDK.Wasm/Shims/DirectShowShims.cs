using System.Runtime.InteropServices;

namespace DirectShowLib {
    public static class DsError {
        public static void ThrowExceptionForHR(int hr) { }
        public static string GetErrorText(int hr) => "";
    }

    public static class DsRotEntry { }

    public class DsGuid {
        public static implicit operator Guid(DsGuid g) => Guid.Empty;
    }

    public interface IBaseFilter { }
    public interface IFilterGraph {
        int AddFilter(IBaseFilter pFilter, string pName);
        int RemoveFilter(IBaseFilter pFilter);
        int EnumFilters(out object ppEnum);
        int FindFilterByName(string pName, out IBaseFilter? ppFilter);
        int ConnectDirect(IPin ppinOut, IPin ppinIn, AMMediaType? pmt);
        int Disconnect(IPin ppin);
    }
    public interface IGraphBuilder : IFilterGraph {
        int RenderFile(string lpcwstrFile, string? lpcwstrPlayList);
        int Render(IPin ppinOut);
    }
    public interface IFilterGraph2 : IGraphBuilder {
        int AddSourceFilterForMoniker(object pMoniker, object pCtx, string lpcwstrFilterName, out IBaseFilter ppFilter);
    }
    public interface IMediaControl {
        int Run();
        int Pause();
        int Stop();
        int GetState(int msTimeout, out FilterState pfs);
    }
    public interface IMediaSeeking {
        int SetPositions(DsLong pCurrent, AMSeekingSeekingFlags dwCurrentFlags, DsLong? pStop, AMSeekingSeekingFlags dwStopFlags);
        int GetPositions(out long pCurrent, out long pStop);
        int GetCurrentPosition(out long pCurrent);
        int GetDuration(out long pDuration);
        int SetRate(double dRate);
        int GetRate(out double pdRate);
        int SetTimeFormat(Guid pFormat);
    }
    public interface IMediaPosition {
        int get_CurrentPosition(out double pCurrent);
        int put_CurrentPosition(double llTime);
        int get_Duration(out double pLength);
        int put_Rate(double dRate);
        int get_Rate(out double pdRate);
    }
    public interface IMediaEventEx {
        int GetEvent(out EventCode lEventCode, out IntPtr lParam1, out IntPtr lParam2, int msTimeout);
        int FreeEventParams(EventCode lEvCode, IntPtr lParam1, IntPtr lParam2);
    }
    public interface IBasicAudio {
        int put_Volume(int lVolume);
        int get_Volume(out int plVolume);
        int put_Balance(int lBalance);
        int get_Balance(out int plBalance);
    }
    public interface IPin { }
    public interface IEnumPins { }
    public interface ISampleGrabber { }
    public interface ISampleGrabberCB {
        int SampleCB(double sampleTime, IMediaSample pSample);
        int BufferCB(double sampleTime, IntPtr pBuffer, int bufferLen);
    }
    public interface IMediaSample {
        int GetPointer(out IntPtr ppBuffer);
        int GetSize();
        int GetActualDataLength();
    }
    public interface IReferenceClock { }
    public interface IMediaFilter : IBaseFilter {
        int SetSyncSource(IReferenceClock? pClock);
        int GetState(int dwMilliSecsTimeout, out FilterState filtState);
    }
    public interface IVMRFilterConfig9 { }
    public interface IVMRWindowlessControl9 { }
    public interface IVMRSurfaceAllocator9 { }
    public interface IVMRSurfaceAllocatorNotify9 { }
    public interface IVMRImagePresenter9 { }
    public interface IVideoWindow { }
    public interface IBasicVideo { }

    public class DsLong {
        public long Value;
        public DsLong(long v) { Value = v; }
        public static DsLong FromInt64(long v) => new(v);
        public static implicit operator long(DsLong l) => l.Value;
        public static implicit operator DsLong(long l) => new(l);
    }

    public enum FilterState { Stopped = 0, Paused = 1, Running = 2 }
    [Flags] public enum AMSeekingSeekingFlags { NoPositioning = 0, AbsolutePositioning = 1, RelativePositioning = 2, NoFlush = 0x10 }
    public enum EventCode { Complete = 1, UserAbort = 2, ErrorAbort = 3 }
    public enum PinDirection { Input = 0, Output = 1 }

    [StructLayout(LayoutKind.Sequential)]
    public class AMMediaType {
        public Guid majorType;
        public Guid subType;
        public bool fixedSizeSamples;
        public bool temporalCompression;
        public int sampleSize;
        public Guid formatType;
        public IntPtr unkPtr;
        public int formatSize;
        public IntPtr formatPtr;
    }

    [StructLayout(LayoutKind.Sequential)]
    public class VideoInfoHeader {
        public DsRect SrcRect = new();
        public DsRect TargetRect = new();
        public int BitRate;
        public int BitErrorRate;
        public long AvgTimePerFrame;
        public BitmapInfoHeader BmiHeader = new();
    }

    [StructLayout(LayoutKind.Sequential)]
    public class DsRect {
        public int left, top, right, bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    public class BitmapInfoHeader {
        public int Size;
        public int Width;
        public int Height;
        public short Planes;
        public short BitCount;
        public int Compression;
        public int ImageSize;
        public int XPelsPerMeter;
        public int YPelsPerMeter;
        public int ClrUsed;
        public int ClrImportant;
    }

    public static class MediaType {
        public static readonly Guid Video = Guid.Empty;
        public static readonly Guid Audio = Guid.Empty;
    }
    public static class MediaSubType {
        public static readonly Guid RGB24 = Guid.Empty;
        public static readonly Guid RGB32 = Guid.Empty;
        public static readonly Guid ARGB32 = Guid.Empty;
    }
    public static class FormatType {
        public static readonly Guid VideoInfo = Guid.Empty;
        public static readonly Guid WaveEx = Guid.Empty;
    }
    public static class TimeFormat {
        public static readonly Guid MediaTime = Guid.Empty;
    }
    public static class DsUtils {
        public static void FreeAMMediaType(AMMediaType? mediaType) { }
    }
    public class FilterGraph { }
    public class SampleGrabber { }
    public class NullRenderer { }
}
