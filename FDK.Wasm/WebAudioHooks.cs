namespace FDK;

/// <summary>
/// Runtime hook bridge connecting FDK19's CSound / ISoundDevice to the browser's
/// Web Audio API (webaudio-bridge.js).
/// </summary>
public static class WebAudioHooks {
    public static bool Enabled { get; set; }

    public static Func<double>? GetCurrentTimeMs;
    public static Action<double>? SetMasterVolume;
    public static Action<int, double>? SetGroupVolume;
    public static Func<byte[], int, int>? DecodeAudioSync;
    public static Func<string, int, int>? LoadSoundFile;
    public static Func<int, double>? GetDurationMs;
    public static Func<int, bool, bool, bool>? Play;
    public static Action<int>? Stop;
    public static Action<int>? Pause;
    public static Action<int, double>? SetVolume;
    public static Action<int, double>? SetPan;
    public static Action<int, double>? SetPlaybackRate;
    public static Func<int, double>? GetPositionMs;
    public static Func<int, bool>? IsPlaying;
    public static Action<int>? Dispose;
}

internal sealed class CSoundDeviceWebAudio : ISoundDevice {
    public ESoundDeviceType e出力デバイス => ESoundDeviceType.DirectSound;
    private int _masterVolume = 100;
    public int nMasterVolume {
        get => _masterVolume;
        set {
            _masterVolume = Math.Clamp(value, 0, 100);
            WebAudioHooks.SetMasterVolume?.Invoke(_masterVolume / 100.0);
        }
    }

    public long n実出力遅延ms => 10;
    public long n実バッファサイズms => 256;
    public long n経過時間ms => (long)(WebAudioHooks.GetCurrentTimeMs?.Invoke() ?? 0);
    public long n経過時間を更新したシステム時刻ms => n経過時間ms;
    public CTimer tmシステムタイマ { get; } = new(CTimer.E種別.MultiMedia);

    public CSound tサウンドを作成する(string strファイル名, ESoundGroup soundGroup) {
        var s = new CSound(soundGroup);
        tサウンドを作成する(strファイル名, s);
        return s;
    }

    public void tサウンドを作成する(string strファイル名, CSound sound) {
        if (WebAudioHooks.LoadSoundFile != null && File.Exists(strファイル名)) {
            int id = WebAudioHooks.LoadSoundFile(strファイル名, (int)sound.SoundGroup);
            sound.WebAudioId = id;
            sound.SetWebAudioDurationMs((int)(WebAudioHooks.GetDurationMs?.Invoke(id) ?? 0));
            sound.strファイル名 = strファイル名;
        }
    }

    public void tサウンドを作成する(byte[] byArrWAVファイルイメージ, CSound sound) {
        if (WebAudioHooks.DecodeAudioSync != null && byArrWAVファイルイメージ != null && byArrWAVファイルイメージ.Length > 0) {
            int id = WebAudioHooks.DecodeAudioSync(byArrWAVファイルイメージ, (int)sound.SoundGroup);
            sound.WebAudioId = id;
            sound.SetWebAudioDurationMs((int)(WebAudioHooks.GetDurationMs?.Invoke(id) ?? 0));
        }
    }

    public void Dispose() {
        tmシステムタイマ.Dispose();
    }
}
