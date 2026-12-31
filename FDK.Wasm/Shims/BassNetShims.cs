namespace Un4seen.Bass {
    public static class BassNet {
        public static void Registration(string email, string regKey) { }
    }

    public static class Bass {
        public static int BASS_ErrorGetCode() => 0;
        public static bool BASS_Init(int device, int freq, BASSInit flags, IntPtr win) => true;
        public static bool BASS_Free() => true;
        public static bool BASS_Start() => true;
        public static bool BASS_Stop() => true;
        public static bool BASS_Pause() => true;
        public static bool BASS_SetConfig(BASSConfig option, int newvalue) => true;
        public static bool BASS_SetConfig(BASSConfig option, bool newvalue) => true;
        public static int BASS_GetConfig(BASSConfig option) => 0;
        public static bool BASS_GetInfo(BASS_INFO info) => true;
        public static BASS_INFO BASS_GetInfo() => new();
        public static int BASS_StreamCreateFile(string file, long offset, long length, BASSFlag flags) => 0;
        public static int BASS_StreamCreateFile(IntPtr memory, long offset, long length, BASSFlag flags) => 0;
        public static int BASS_StreamCreateFile(byte[] memory, long offset, long length, BASSFlag flags) => 0;
        public static bool BASS_StreamFree(int handle) => true;
        public static bool BASS_ChannelPlay(int handle, bool restart) => true;
        public static bool BASS_ChannelStop(int handle) => true;
        public static bool BASS_ChannelUpdate(int handle, int length) => true;
        public static bool BASS_ChannelPause(int handle) => true;
        public static bool BASS_ChannelSetPosition(int handle, long pos, BASSMode mode) => true;
        public static bool BASS_ChannelSetPosition(int handle, long pos) => true;
        public static long BASS_ChannelGetPosition(int handle) => 0;
        public static long BASS_ChannelGetPosition(int handle, BASSMode mode) => 0;
        public static long BASS_ChannelGetLength(int handle) => 0;
        public static long BASS_ChannelGetLength(int handle, BASSMode mode) => 0;
        public static double BASS_ChannelBytes2Seconds(int handle, long pos) => 0;
        public static long BASS_ChannelSeconds2Bytes(int handle, double pos) => 0;
        public static BASSActive BASS_ChannelIsActive(int handle) => BASSActive.BASS_ACTIVE_STOPPED;
        public static bool BASS_ChannelSetAttribute(int handle, BASSAttribute attrib, float value) => true;
        public static bool BASS_ChannelGetAttribute(int handle, BASSAttribute attrib, ref float value) { value = 0; return true; }
        public static bool BASS_ChannelGetInfo(int handle, BASS_CHANNELINFO info) => true;
        public static int BASS_ChannelGetData(int handle, float[] buffer, int length) => 0;
        public static int BASS_ChannelGetData(int handle, byte[] buffer, int length) => 0;
        public static int BASS_ChannelGetData(int handle, IntPtr buffer, int length) => 0;
        public static float BASS_ChannelGetLevel(int handle) => 0;
        public static bool BASS_ChannelSetSync(int handle, BASSSync type, long param, SYNCPROC proc, IntPtr user) => true;
        public static bool BASS_ChannelRemoveSync(int handle, int sync) => true;
        public static bool BASS_SetDevice(int device) => true;
        public static int BASS_GetDevice() => 0;
        public static int BASS_GetDeviceCount() => 1;
        public static BASS_DEVICEINFO BASS_GetDeviceInfo(int device) => new();
        public static bool BASS_GetDeviceInfo(int device, BASS_DEVICEINFO info) => true;
        public static bool BASS_PluginLoad(string file) => false;
        public static int BASS_PluginLoadDirectory(string dir) => 0;
        public static int BASS_ChannelSetFX(int handle, BASSFXType type, int priority) => 0;
        public static bool BASS_ChannelRemoveFX(int handle, int fx) => true;
        public static bool BASS_FXSetParameters(int handle, object par) => true;
        public static bool BASS_FXGetParameters(int handle, object par) => true;
        public static int BASS_ChannelFlags(int handle, BASSFlag flags, BASSFlag mask) => 0;
    }

    public delegate void SYNCPROC(int handle, int channel, int data, IntPtr user);

    [Flags]
    public enum BASSInit {
        BASS_DEVICE_DEFAULT = 0,
        BASS_DEVICE_8BITS = 1,
        BASS_DEVICE_MONO = 2,
        BASS_DEVICE_3D = 4,
        BASS_DEVICE_LATENCY = 0x100,
        BASS_DEVICE_CPSPEAKERS = 0x400,
        BASS_DEVICE_SPEAKERS = 0x800,
        BASS_DEVICE_NOSPEAKER = 0x1000,
        BASS_DEVICE_DMIX = 0x2000,
        BASS_DEVICE_FREQ = 0x4000,
    }

    public enum BASSConfig {
        BASS_CONFIG_BUFFER = 0,
        BASS_CONFIG_UPDATEPERIOD = 1,
        BASS_CONFIG_GVOL_SAMPLE = 4,
        BASS_CONFIG_GVOL_STREAM = 5,
        BASS_CONFIG_GVOL_MUSIC = 6,
        BASS_CONFIG_CURVE_VOL = 7,
        BASS_CONFIG_CURVE_PAN = 8,
        BASS_CONFIG_FLOATDSP = 9,
        BASS_CONFIG_VISTA_TRUEPOS = 30,
        BASS_CONFIG_DEV_BUFFER = 27,
        BASS_CONFIG_DEV_NONSTOP = 50,
        BASS_CONFIG_UPDATETHREADS = 24,
    }

    [Flags]
    public enum BASSFlag {
        BASS_DEFAULT = 0,
        BASS_SAMPLE_8BITS = 1,
        BASS_SPEAKER_FRONT = 0x1000000,
        BASS_SAMPLE_FLOAT = 0x100,
        BASS_SAMPLE_MONO = 2,
        BASS_SAMPLE_LOOP = 4,
        BASS_SAMPLE_3D = 8,
        BASS_SAMPLE_SOFTWARE = 0x10,
        BASS_STREAM_PRESCAN = 0x20000,
        BASS_STREAM_AUTOFREE = 0x40000,
        BASS_STREAM_DECODE = 0x200000,
        BASS_MIXER_END = 0x10000,
        BASS_MIXER_NONSTOP = 0x20000,
        BASS_MIXER_DOWNMIX = 0x400000,
        BASS_MIXER_MATRIX = 0x10000,
        BASS_MIXER_NORAMPIN = 0x800000,
        BASS_MIXER_PAUSE = 0x20000,
        BASS_MIXER_LIMIT = 0x4000,
        BASS_FX_FREESOURCE = 0x10000,
        BASS_FX_TEMPO_ALGO_LINEAR = 0x100,
        BASS_UNICODE = -2147483648,
    }

    public enum BASSMode {
        BASS_POS_BYTES = 0,
        BASS_POS_MUSIC_ORDER = 1,
        BASS_POS_OGG = 3,
        BASS_POS_DECODE = 0x10000000,
        BASS_POS_RESET = 0x2000000,
        BASS_POS_RELATIVE = 0x4000000,
    }

    public enum BASSActive {
        BASS_ACTIVE_STOPPED = 0,
        BASS_ACTIVE_PLAYING = 1,
        BASS_ACTIVE_STALLED = 2,
        BASS_ACTIVE_PAUSED = 3,
    }

    public enum BASSAttribute {
        BASS_ATTRIB_FREQ = 1,
        BASS_ATTRIB_VOL = 2,
        BASS_ATTRIB_PAN = 3,
        BASS_ATTRIB_EAXMIX = 4,
        BASS_ATTRIB_NOBUFFER = 5,
        BASS_ATTRIB_CPU = 7,
        BASS_ATTRIB_SRC = 8,
        BASS_ATTRIB_TEMPO = 0x10000,
        BASS_ATTRIB_TEMPO_PITCH = 0x10001,
        BASS_ATTRIB_TEMPO_FREQ = 0x10002,
        BASS_ATTRIB_TEMPO_OPTION_USE_QUICKALGO = 0x10011,
    }

    public enum BASSSync {
        BASS_SYNC_POS = 0,
        BASS_SYNC_END = 2,
        BASS_SYNC_MIXTIME = 0x40000000,
        BASS_SYNC_ONETIME = -2147483648,
    }

    public enum BASSError {
        BASS_OK = 0,
        BASS_ERROR_UNKNOWN = -1,
    }

    public enum BASSFXType {
        BASS_FX_BFX_VOLUME = 0x10003,
    }

    public sealed class BASS_INFO {
        public int latency;
        public int minbuf;
        public int freq = 44100;
        public int speakers = 2;
    }

    public sealed class BASS_CHANNELINFO {
        public int freq = 44100;
        public int chans = 2;
        public BASSFlag flags;
        public int ctype;
        public int origres;
        public int plugin;
        public int sample;
        public string filename = "";
    }

    public sealed class BASS_DEVICEINFO {
        public string name = "Web Audio";
        public string driver = "webaudio";
        public int flags;
        public bool IsEnabled => true;
        public bool IsDefault => true;
    }
}

namespace Un4seen.Bass.AddOn.Mix {
    using Un4seen.Bass;

    public static class BassMix {
        public static int BASS_Mixer_StreamCreate(int freq, int chans, BASSFlag flags) => 0;
        public static bool BASS_Mixer_StreamAddChannel(int handle, int channel, BASSFlag flags) => true;
        public static bool BASS_Mixer_ChannelRemove(int handle) => true;
        public static bool BASS_Mixer_ChannelPlay(int handle) => true;
        public static bool BASS_Mixer_ChannelPause(int handle) => true;
        public static long BASS_Mixer_ChannelGetPosition(int handle, BASSMode mode) => 0;
        public static long BASS_Mixer_ChannelGetPosition(int handle) => 0;
        public static bool BASS_Mixer_ChannelSetPosition(int handle, long pos, BASSMode mode) => true;
        public static bool BASS_Mixer_ChannelSetPosition(int handle, long pos) => true;
        public static BASSActive BASS_Mixer_ChannelIsActive(int handle) => BASSActive.BASS_ACTIVE_STOPPED;
        public static int BASS_Mixer_ChannelFlags(int handle, BASSFlag flags, BASSFlag mask) => 0;
        public static bool BASS_Mixer_ChannelSetMatrix(int handle, float[,] matrix) => true;
        public static int BASS_Mixer_ChannelGetMixer(int handle) => 0;
        public static int BASS_Mixer_ChannelGetData(int handle, float[] buffer, int length) => 0;
    }
}

namespace Un4seen.Bass.AddOn.Fx {
    using Un4seen.Bass;

    public static class BassFx {
        public static int BASS_FX_TempoCreate(int chan, BASSFlag flags) => chan;
        public static int BASS_FX_GetVersion() => 0;
    }

    public sealed class BASS_BFX_VOLUME {
        public int lChannel;
        public float fVolume = 1.0f;
    }
}

namespace Un4seen.BassAsio {
    public static class BassAsio {
        public static bool BASS_ASIO_Init(int device, BASSASIOInit flags) => false;
        public static bool BASS_ASIO_Free() => true;
        public static bool BASS_ASIO_Start(int buflen, int threads) => false;
        public static bool BASS_ASIO_Stop() => true;
        public static bool BASS_ASIO_SetRate(double rate) => false;
        public static double BASS_ASIO_GetRate() => 44100;
        public static int BASS_ASIO_GetLatency(bool input) => 0;
        public static bool BASS_ASIO_GetInfo(BASS_ASIO_INFO info) => false;
        public static BASS_ASIO_INFO BASS_ASIO_GetInfo() => new();
        public static int BASS_ASIO_GetDeviceCount() => 0;
        public static BASS_ASIO_DEVICEINFO[] BASS_ASIO_GetDeviceInfos() => Array.Empty<BASS_ASIO_DEVICEINFO>();
        public static bool BASS_ASIO_ChannelEnable(bool input, int channel, ASIOPROC proc, IntPtr user) => false;
        public static bool BASS_ASIO_ChannelJoin(bool input, int channel, int channel2) => false;
        public static bool BASS_ASIO_ChannelSetFormat(bool input, int channel, BASSASIOFormat format) => false;
        public static bool BASS_ASIO_ChannelSetRate(bool input, int channel, double rate) => false;
        public static int BASS_ASIO_ErrorGetCode() => 0;
        public static bool BASS_ASIO_SetDevice(int device) => false;
        public static int BASS_ASIO_GetDevice() => -1;
    }

    public delegate int ASIOPROC(bool input, int channel, IntPtr buffer, int length, IntPtr user);

    [Flags]
    public enum BASSASIOInit { BASS_ASIO_DEFAULT = 0, BASS_ASIO_THREAD = 1 }
    public enum BASSASIOFormat { BASS_ASIO_FORMAT_FLOAT = 19, BASS_ASIO_FORMAT_16BIT = 16 }

    public sealed class BASS_ASIO_INFO {
        public string name = "";
        public int bufpref;
        public int bufmin;
        public int bufmax;
        public int bufgran;
        public int outputs;
    }

    public sealed class BASS_ASIO_DEVICEINFO {
        public string name = "";
        public string driver = "";
    }
}

namespace Un4seen.BassWasapi {
    public static class BassWasapi {
        public static bool BASS_WASAPI_Init(int device, int freq, int chans, BASSWASAPIInit flags, float buffer, float period, WASAPIPROC proc, IntPtr user) => false;
        public static bool BASS_WASAPI_Free() => true;
        public static bool BASS_WASAPI_Start() => false;
        public static bool BASS_WASAPI_Stop(bool reset) => true;
        public static bool BASS_WASAPI_IsStarted() => false;
        public static bool BASS_WASAPI_GetInfo(BASS_WASAPI_INFO info) => false;
        public static BASS_WASAPI_INFO BASS_WASAPI_GetInfo() => new();
        public static int BASS_WASAPI_GetDevice() => -1;
        public static bool BASS_WASAPI_SetDevice(int device) => false;
        public static int BASS_WASAPI_GetDeviceCount() => 0;
        public static BASS_WASAPI_DEVICEINFO BASS_WASAPI_GetDeviceInfo(int device) => new();
        public static int BASS_WASAPI_CheckFormat(int device, int freq, int chans, BASSWASAPIInit flags) => 0;
        public static int BASS_WASAPI_ErrorGetCode() => 0;
    }

    public delegate int WASAPIPROC(IntPtr buffer, int length, IntPtr user);

    [Flags]
    public enum BASSWASAPIInit {
        BASS_WASAPI_AUTOFORMAT = 0x10,
        BASS_WASAPI_SHARED = 0,
        BASS_WASAPI_EXCLUSIVE = 1,
        BASS_WASAPI_BUFFER = 0x20,
        BASS_WASAPI_EVENT = 0x100,
    }

    public sealed class BASS_WASAPI_INFO {
        public int initflags;
        public int freq = 44100;
        public int chans = 2;
        public int buflen;
    }

    public sealed class BASS_WASAPI_DEVICEINFO {
        public string name = "";
        public int mixfreq;
        public int mixchans;
        public bool IsEnabled => false;
        public bool IsDefault => false;
        public bool IsInput => false;
        public bool IsLoopback => false;
    }
}
