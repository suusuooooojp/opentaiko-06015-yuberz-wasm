using SharpDX.Direct3D9;

namespace SampleFramework {
    public class AdapterInfo9 {
        public int AdapterOrdinal;
        public AdapterDetails Description { get; } = new();
        public List<DisplayMode> DisplayModes { get; } = new() { new DisplayMode { Width = 1280, Height = 720, RefreshRate = 60, Format = Format.X8R8G8B8 } };
        public List<DeviceInfo9> Devices { get; } = new();
        public AdapterInfo9() {
            var dev = new DeviceInfo9(this);
            Devices.Add(dev);
        }
    }
    public class DeviceInfo9 {
        public int AdapterOrdinal;
        public DeviceType DeviceType = DeviceType.Hardware;
        public Capabilities Capabilities = Capabilities.Default;
        public List<SettingsCombo9> SettingCombos { get; } = new();
        public List<SettingsCombo9> DeviceSettings { get; } = new();
        public DeviceInfo9() : this(null) { }
        public DeviceInfo9(AdapterInfo9? adapter) {
            var combo = new SettingsCombo9 { AdapterInfo = adapter, DeviceInfo = this };
            SettingCombos.Add(combo);
            DeviceSettings.Add(combo);
        }
    }
    public class SettingsCombo9 {
        public int AdapterOrdinal;
        public DeviceType DeviceType = DeviceType.Hardware;
        public Format AdapterFormat = Format.X8R8G8B8;
        public Format BackBufferFormat = Format.A8R8G8B8;
        public bool Windowed = true;
        public AdapterInfo9? AdapterInfo { get; set; }
        public DeviceInfo9? DeviceInfo { get; set; }
        public List<Format> DepthStencilFormats { get; } = new() { Format.D16 };
        public List<MultisampleType> MultisampleTypes { get; } = new() { MultisampleType.None };
        public List<int> MultisampleQualities { get; } = new() { 0 };
        public List<PresentInterval> PresentIntervals { get; } = new() { PresentInterval.Default };
    }
    public static class Enumeration9 {
        public static bool HasEnumerated { get; set; } = true;
        public static DeviceSettings MinimumSettings { get; set; } = new();
        public static List<AdapterInfo9> Adapters { get; } = new() { new AdapterInfo9() };
        public static void Enumerate() { HasEnumerated = true; }
        public static void Enumerate(Direct3D d3d) { HasEnumerated = true; }
        public static SettingsCombo9 GetDeviceSettingsCombo(int adapter, DeviceType type, Format adapterFmt, Format backFmt, bool windowed) => new();
        public static DeviceInfo9 GetDeviceInfo(int adapter, DeviceType type) => new();
    }
    public static class ConversionMethods {
        public static Format ToDirect3D9(SharpDX.DXGI.Format format) => Format.A8R8G8B8;
        public static SharpDX.DXGI.Format ToDXGI(Format format) => SharpDX.DXGI.Format.R8G8B8A8_UNorm;
        public static int GetDepthBits(Format format) => 16;
        public static int GetStencilBits(Format format) => 0;
        public static int GetColorBits(Format format) => 32;
        public static float GetRefreshRate(SharpDX.DXGI.Rational r) => r.Denominator > 0 ? (float)r.Numerator / r.Denominator : 60f;
        public static SharpDX.DXGI.Rational GetRefreshRateRational(int rate) => new(rate, 1);
    }
}

namespace FDK {
    public class CSoundDeviceWASAPI : ISoundDevice {
        public enum Eデバイスモード { 排他, 共有 }
        public ESoundDeviceType e出力デバイス => ESoundDeviceType.SharedWASAPI;
        public int nMasterVolume { get; set; } = 100;
        public long n実出力遅延ms => 0;
        public long n実バッファサイズms => 0;
        public long n経過時間ms => 0;
        public long n経過時間を更新したシステム時刻ms => 0;
        public CTimer tmシステムタイマ { get; } = new(CTimer.E種別.MultiMedia);
        public CSoundDeviceWASAPI(Eデバイスモード mode, int buf, int period) { }
        public CSoundDeviceWASAPI(Eデバイスモード mode, int buf, int period, int a) { }
        public CSound tサウンドを作成する(string f, ESoundGroup g) => new(g);
        public void tサウンドを作成する(string f, CSound s) { }
        public void tサウンドを作成する(byte[] b, CSound s) { }
        public void Dispose() => tmシステムタイマ.Dispose();
    }

    public class CSoundDeviceASIO : ISoundDevice {
        public ESoundDeviceType e出力デバイス => ESoundDeviceType.ASIO;
        public int nMasterVolume { get; set; } = 100;
        public long n実出力遅延ms => 0;
        public long n実バッファサイズms => 0;
        public long n経過時間ms => 0;
        public long n経過時間を更新したシステム時刻ms => 0;
        public CTimer tmシステムタイマ { get; } = new(CTimer.E種別.MultiMedia);
        public CSoundDeviceASIO(int buf, int idx) { }
        public CSound tサウンドを作成する(string f, ESoundGroup g) => new(g);
        public void tサウンドを作成する(string f, CSound s) { }
        public void tサウンドを作成する(byte[] b, CSound s) { }
        public void Dispose() => tmシステムタイマ.Dispose();
    }

    public static class CEnumerateAllAsioDevices {
        public static string[] GetAllASIODevices() => Array.Empty<string>();
    }
}

namespace FDK {
    public static class CDStoWAVFileImage {
        public static void t変換(string fileName, out byte[] wavImage) { wavImage = Array.Empty<byte>(); }
    }

    public class CDirectShow : IDisposable {
        public enum E再生状態 { Stopped, Paused, Running }
        public bool b再生中 => false;
        public bool b終了 => true;
        public bool b読み込み完了 => false;
        public bool b一時停止中 => false;
        public bool b映像のみ => false;
        public bool b上下反転 { get; set; }
        public DirectShowLib.IMediaControl MediaCtrl => null;
        public DirectShowLib.IMediaSeeking MediaSeeking => null;
        public void t現時点における最新のスナップイメージをTextureに転写する(CTexture tx) { }
        public int n幅px => 0;
        public int n高さpx => 0;
        public int nフレームレート => 0;
        public long nデータサイズbyte => 0;
        public double db再生速度 { get; set; } = 1.0;
        public double db長さms => 0;
        public double db現在位置ms { get; set; }
        public int n音量 { get; set; } = 100;
        public int n位置 { get; set; }
        public string strファイル名 { get; set; } = "";
        public E再生状態 e状態 => E再生状態.Stopped;
        public CDirectShow(string fileName, IntPtr hWnd, bool noAudio) { strファイル名 = fileName; }
        public void t再生開始() { }
        public void t再生停止() { }
        public void t一時停止() { }
        public void t再開() { }
        public void t現在位置を先頭に戻す() { }
        public void t現時点のフレーム画像をテクスチャに転送する(ref CTexture tx) { }
        public void t現時点のフレーム画像をテクスチャに転送する(CTexture tx) { }
        public void t映像サイズを取得する(out int width, out int height) { width = 0; height = 0; }
        public void t再生位置を変更する(double ms) { }
        public void Dispose() { }
    }
}
