using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using FDK;
using HarfBuzzSharp;
using Microsoft.Data.Sqlite;
using SkiaSharp;

namespace OpenTaikoWasm;

internal static partial class HostInterop {
    [JSImport("setHudStatus", "host-bridge.js")]
    internal static partial void SetHudStatus(string text);

    [JSImport("reportChecksJson", "host-bridge.js")]
    internal static partial void ReportChecksJson(string json);

    [JSImport("reportGameStateJson", "host-bridge.js")]
    internal static partial void ReportGameStateJson(string json);

    [JSImport("getCanvasSize", "host-bridge.js")]
    internal static partial string GetCanvasSize();
}

internal static partial class WebAudioInterop {
    [JSImport("waGetState", "webaudio-bridge.js")]
    internal static partial string GetState();

    [JSImport("waGetCurrentTimeMs", "webaudio-bridge.js")]
    internal static partial double GetCurrentTimeMs();

    [JSImport("waSetMasterVolume", "webaudio-bridge.js")]
    internal static partial void SetMasterVolume(double vol);

    [JSImport("waSetGroupVolume", "webaudio-bridge.js")]
    internal static partial void SetGroupVolume(int group, double vol);

    [JSImport("waRegisterAndDecode", "webaudio-bridge.js")]
    internal static partial int RegisterAndDecode(byte[] bytes, int group);

    [JSImport("waGetDurationMs", "webaudio-bridge.js")]
    internal static partial double GetDurationMs(int id);

    [JSImport("waPlay", "webaudio-bridge.js")]
    internal static partial bool Play(int id, bool fromStart, bool loop);

    [JSImport("waStop", "webaudio-bridge.js")]
    internal static partial void Stop(int id);

    [JSImport("waPause", "webaudio-bridge.js")]
    internal static partial void Pause(int id);

    [JSImport("waSetVolume", "webaudio-bridge.js")]
    internal static partial void SetVolume(int id, double vol);

    [JSImport("waSetPan", "webaudio-bridge.js")]
    internal static partial void SetPan(int id, double pan);

    [JSImport("waSetPlaybackRate", "webaudio-bridge.js")]
    internal static partial void SetPlaybackRate(int id, double rate);

    [JSImport("waGetPositionMs", "webaudio-bridge.js")]
    internal static partial double GetPositionMs(int id);

    [JSImport("waIsPlaying", "webaudio-bridge.js")]
    internal static partial bool IsPlaying(int id);

    [JSImport("waDispose", "webaudio-bridge.js")]
    internal static partial void Dispose(int id);
}

internal static partial class NativeProbes {
    [DllImport("lua54", EntryPoint = "luaL_newstate")]
    internal static extern IntPtr LuaNewState();
    [DllImport("lua54", EntryPoint = "luaL_openlibs")]
    internal static extern void LuaOpenLibs(IntPtr L);
    [DllImport("lua54", EntryPoint = "luaL_loadbufferx")]
    internal static unsafe extern int LuaLoadBuffer(IntPtr L, byte* buff, nuint sz, byte* name, IntPtr mode);
    [DllImport("lua54", EntryPoint = "lua_pcallk")]
    internal static extern int LuaPcall(IntPtr L, int nargs, int nresults, int errfunc, IntPtr ctx, IntPtr k);
    [DllImport("lua54", EntryPoint = "lua_tonumberx")]
    internal static extern double LuaToNumber(IntPtr L, int idx, out int isnum);
    [DllImport("lua54", EntryPoint = "lua_close")]
    internal static extern void LuaClose(IntPtr L);

    [DllImport("lmdb_probe", EntryPoint = "otk_lmdb_selftest")]
    internal static extern int LmdbSelftest(string path);
    [DllImport("lmdb_probe", EntryPoint = "otk_lmdb_version")]
    internal static extern IntPtr LmdbVersion();
}

public static partial class HostExports {
    internal static TJAPlayer3.TJAPlayer3? GameInstance;
    private static int _frameCount;
    private static double _lastReportMs;
    private static bool _dumpedLog;

    [JSExport]
    public static void OnKeyEvent(string code, bool isDown, bool isRepeat) {
        try {
            if (isRepeat) return;
            var key = BrowserInputBridge.MapDomCodeToSlimDXKey(code);
            if (key == SlimDXKeys.Key.Unknown) return;
            var kb = TJAPlayer3.TJAPlayer3.Input管理?.Keyboard as CInputKeyboard;
            kb?.EnqueueBrowserKey(key, isDown);
        } catch (Exception ex) {
            Console.Error.WriteLine("[OnKeyEvent] " + ex.Message);
        }
    }

    [JSExport]
    public static void TickFrame(double nowMs, double dt) {
        var game = GameInstance;
        if (game == null || game.IsExiting) return;
        try {
            if (_frameCount < 5) {
                var s0 = TJAPlayer3.TJAPlayer3.r現在のステージ;
                Console.WriteLine($"[TickFrame] enter frame={_frameCount} stage={s0?.eステージID} phase={s0?.eフェーズID}");
            }
            WebGL2Bridge.BeginFrame(
                WebGL2Bridge.LogicalWidth, WebGL2Bridge.LogicalHeight,
                WebGL2Bridge.FramebufferWidth, WebGL2Bridge.FramebufferHeight,
                0f, 0f, 0f, 1f);
            game.Tick();
            WebGL2Bridge.EndFrame();
            _frameCount++;
            if (nowMs - _lastReportMs > 500) {
                _lastReportMs = nowMs;
                var st = TJAPlayer3.TJAPlayer3.r現在のステージ;
                var gameStage = TJAPlayer3.TJAPlayer3.stage演奏ドラム画面;
                long score0 = 0;
                int combo0 = 0;
                string curSong = "";
                string curKind = "";
                int childCount = -1;
                bool bBoxOpen = false;
                int ctBoxOpenVal = -1;
                bool bDiffSelect = false;
                try {
                    if (gameStage?.actScore != null) score0 = (long)gameStage.actScore.Get(TJAPlayer3.E楽器パート.DRUMS, 0);
                } catch { }
                try {
                    if (gameStage?.actCombo != null) combo0 = gameStage.actCombo.n現在のコンボ数.P1;
                } catch { }
                try {
                    var sl = TJAPlayer3.TJAPlayer3.stage選曲?.act曲リスト;
                    var cur = sl?.r現在選択中の曲;
                    if (cur != null) {
                        curSong = cur.strタイトル ?? "";
                        curKind = cur.eノード種別.ToString();
                        childCount = cur.list子リスト?.Count ?? -1;
                    }
                    if (sl != null) {
                        bBoxOpen = sl.bBoxOpen;
                        ctBoxOpenVal = sl.ctBoxOpen?.n現在の値 ?? -1;
                    }
                    bDiffSelect = TJAPlayer3.TJAPlayer3.stage選曲?.act難易度選択画面?.bIsDifficltSelect ?? false;
                } catch { }
                var state = new {
                    ok = true,
                    frame = _frameCount,
                    stage = st?.eステージID.ToString() ?? "null",
                    phase = st?.eフェーズID.ToString() ?? "null",
                    lang = TJAPlayer3.TJAPlayer3.ConfigIni?.sLang ?? "",
                    scoreP1 = score0,
                    comboP1 = combo0,
                    songsFound = TJAPlayer3.TJAPlayer3.Songs管理?.list曲ルート?.Count ?? 0,
                    currentSong = curSong,
                    currentKind = curKind,
                    childCount = childCount,
                    bBoxOpen = bBoxOpen,
                    ctBoxOpenVal = ctBoxOpenVal,
                    bDiffSelect = bDiffSelect,
                };
                HostInterop.ReportGameStateJson(JsonSerializer.Serialize(state));
            }
        } catch (Exception ex) {
            Console.Error.WriteLine($"[TickFrame] {ex}");
            HostInterop.ReportGameStateJson(JsonSerializer.Serialize(new {
                ok = false,
                frame = _frameCount,
                error = ex.ToString()
            }));
        }
    }

    [JSExport]
    public static string GetStatusJson() {
        var st = TJAPlayer3.TJAPlayer3.r現在のステージ;
        var gameStage = TJAPlayer3.TJAPlayer3.stage演奏ドラム画面;
        long score0 = 0;
        int combo0 = 0;
        try {
            if (gameStage?.actScore != null) score0 = (long)gameStage.actScore.Get(TJAPlayer3.E楽器パート.DRUMS, 0);
            if (gameStage?.actCombo != null) combo0 = gameStage.actCombo.n現在のコンボ数.P1;
        } catch { }
        return JsonSerializer.Serialize(new {
            frame = _frameCount,
            stage = st?.eステージID.ToString() ?? "null",
            phase = st?.eフェーズID.ToString() ?? "null",
            lang = TJAPlayer3.TJAPlayer3.ConfigIni?.sLang ?? "",
            scoreP1 = score0,
            comboP1 = combo0,
            songsFound = TJAPlayer3.TJAPlayer3.Songs管理?.list曲ルート?.Count ?? 0,
        });
    }
}

internal static class Program {
    private const string AppRoot = "/opentaiko";
    private const string SkinFontRel = "System/JpnNijiiro/Graphics/ipag.ttf";

    private static unsafe (bool ok, string detail) ProbeLua54() {
        try {
            IntPtr L = NativeProbes.LuaNewState();
            if (L == IntPtr.Zero) return (false, "luaL_newstate returned null");
            try {
                NativeProbes.LuaOpenLibs(L);
                var code = Encoding.UTF8.GetBytes("local t = {[0]=42, [1]=7}; return t[0] + t[1]");
                var name = Encoding.UTF8.GetBytes("@probe\0");
                fixed (byte* pCode = code)
                fixed (byte* pName = name) {
                    int rc = NativeProbes.LuaLoadBuffer(L, pCode, (nuint)code.Length, pName, IntPtr.Zero);
                    if (rc != 0) return (false, $"luaL_loadbufferx rc={rc}");
                    rc = NativeProbes.LuaPcall(L, 0, 1, 0, IntPtr.Zero, IntPtr.Zero);
                    if (rc != 0) return (false, $"lua_pcallk rc={rc}");
                    double val = NativeProbes.LuaToNumber(L, -1, out _);
                    return val == 49 ? (true, "Lua 5.4.7 OK (0-based table sum=49)") : (false, $"unexpected val={val}");
                }
            } finally {
                NativeProbes.LuaClose(L);
            }
        } catch (Exception ex) {
            return (false, ex.Message);
        }
    }

    private static (bool ok, string detail) ProbeSqlite() {
        try {
            SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT sqlite_version();";
            var ver = cmd.ExecuteScalar()?.ToString() ?? "";
            cmd.CommandText = "CREATE TABLE t(id INT, name TEXT); INSERT INTO t VALUES(1,'太鼓'); SELECT name FROM t WHERE id=1;";
            var val = cmd.ExecuteScalar()?.ToString() ?? "";
            return (val == "太鼓", $"SQLite {ver} UTF-8='{val}'");
        } catch (Exception ex) {
            return (false, ex.Message);
        }
    }

    private static (bool ok, string detail) ProbeLmdb() {
        try {
            string dir = "/tmp/otk_lmdb_probe";
            Directory.CreateDirectory(dir);
            int rc = NativeProbes.LmdbSelftest(dir);
            IntPtr verPtr = NativeProbes.LmdbVersion();
            string ver = verPtr != IntPtr.Zero ? (Marshal.PtrToStringUTF8(verPtr) ?? "") : "";
            return (rc == 0, $"LMDB rc={rc} {ver}");
        } catch (Exception ex) {
            return (false, ex.Message);
        }
    }

    private static (bool ok, string detail) ProbeSkiaAndHarfBuzz() {
        try {
            using var bmp = new SKBitmap(64, 32, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            using var canvas = new SKCanvas(bmp);
            canvas.Clear(SKColors.Red);
            var px = bmp.GetPixel(10, 10);
            bool skiaOk = px.Red == 255 && px.Alpha == 255;

            using var hbBuf = new HarfBuzzSharp.Buffer();
            hbBuf.AddUtf8("太鼓の達人");
            hbBuf.GuessSegmentProperties();
            return (skiaOk && hbBuf.Length == 5, $"SkiaSharp RGBA=({px.Red},{px.Green},{px.Blue},{px.Alpha}) HarfBuzz len={hbBuf.Length}");
        } catch (Exception ex) {
            return (false, ex.Message);
        }
    }

    private static void WireWebAudio() {
        WebAudioHooks.Enabled = true;
        WebAudioHooks.GetCurrentTimeMs = () => WebAudioInterop.GetCurrentTimeMs();
        WebAudioHooks.SetMasterVolume = (v) => WebAudioInterop.SetMasterVolume(v);
        WebAudioHooks.SetGroupVolume = (g, v) => WebAudioInterop.SetGroupVolume(g, v);
        WebAudioHooks.DecodeAudioSync = (bytes, g) => WebAudioInterop.RegisterAndDecode(bytes, g);
        WebAudioHooks.LoadSoundFile = (path, g) => {
            try {
                if (!File.Exists(path)) return -1;
                var bytes = File.ReadAllBytes(path);
                return WebAudioInterop.RegisterAndDecode(bytes, g);
            } catch { return -1; }
        };
        WebAudioHooks.GetDurationMs = (id) => WebAudioInterop.GetDurationMs(id);
        WebAudioHooks.Play = (id, loop, fromStart) => WebAudioInterop.Play(id, fromStart, loop);
        WebAudioHooks.Stop = (id) => WebAudioInterop.Stop(id);
        WebAudioHooks.Pause = (id) => WebAudioInterop.Pause(id);
        WebAudioHooks.SetVolume = (id, v) => WebAudioInterop.SetVolume(id, v);
        WebAudioHooks.SetPan = (id, p) => WebAudioInterop.SetPan(id, p);
        WebAudioHooks.SetPlaybackRate = (id, r) => WebAudioInterop.SetPlaybackRate(id, r);
        WebAudioHooks.GetPositionMs = (id) => WebAudioInterop.GetPositionMs(id);
        WebAudioHooks.IsPlaying = (id) => WebAudioInterop.IsPlaying(id);
        WebAudioHooks.Dispose = (id) => WebAudioInterop.Dispose(id);
    }

    public static void Main(string[] args) {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Console.WriteLine("[OpenTaiko-WASM] Starting OpenTaiko 0.5.2.1 + JpnNijiiro (Nijiiro Style) Skin...");

        // 1. WebGL2
        int glCtx = WebGL2Bridge.Init("#canvas", 1, 0);
        bool webglOk = glCtx > 0;
        var glDetail = webglOk ? $"{WebGL2Bridge.GetVersion()} | {WebGL2Bridge.GetRenderer()}" : $"init failed ({glCtx})";

        // 2. Lua 5.4
        var lua = ProbeLua54();

        // 3. SQLite 3.46.1
        var sqlite = ProbeSqlite();

        // 4. LMDB 0.9.33
        var lmdb = ProbeLmdb();

        // 5 & 6. SkiaSharp 2.88.8 & HarfBuzzSharp 7.3.0.2
        var skhb = ProbeSkiaAndHarfBuzz();

        // 7. Web Audio API
        WireWebAudio();
        string waState = WebAudioInterop.GetState();
        bool waOk = !string.IsNullOrEmpty(waState) && waState != "uninitialized";

        bool allPassed = webglOk && lua.ok && sqlite.ok && lmdb.ok && skhb.ok && waOk;
        var checks = new {
            allPassed,
            webgl2 = new { ok = webglOk, detail = glDetail },
            lua54 = new { ok = lua.ok, detail = lua.detail },
            sqlite3 = new { ok = sqlite.ok, detail = sqlite.detail },
            lmdb = new { ok = lmdb.ok, detail = lmdb.detail },
            skiasharp = new { ok = skhb.ok, detail = skhb.detail },
            harfbuzz = new { ok = skhb.ok, detail = "HarfBuzzSharp 7.3.0.2 OK" },
            webaudio = new { ok = waOk, state = waState },
        };
        HostInterop.ReportChecksJson(JsonSerializer.Serialize(checks));
        Console.WriteLine($"[OpenTaiko-WASM] 7-Subsystem Probe: allPassed={allPassed}");

        if (!Directory.Exists(AppRoot)) {
            HostInterop.SetHudStatus("サブシステム検証完了 (/opentaiko アセット未マウント)");
            return;
        }

        // Preload bundled .otf fonts into System.Drawing.FontCache with Japanese aliases
        var fontSpecs = new (string rel, string[] aliases)[] {
            ("Fonts/FOT-大江戸勘亭流 Std E.otf", new[] { "FOT-大江戸勘亭流 Std E", "FOT-OedoKanteiryu Std E", "OedoKanteiryu" }),
            ("Fonts/DF-MaruGothic-Pro-5.otf", new[] { "ＤＦ太丸ゴシック体 Pro-5", "DF太丸ゴシック体 Pro-5", "DFMaruGothic-Pro-5", "DF-MaruGothic-Pro-5", "DFP太丸ゴシック体 Pro-5" }),
        };
        int loadedFonts = 0;
        foreach (var (rel, aliases) in fontSpecs) {
            string p = Path.Combine(AppRoot, rel);
            if (File.Exists(p)) {
                var tf = System.Drawing.FontCache.LoadFile(p);
                if (tf != null) {
                    foreach (var alias in aliases)
                        System.Drawing.FontCache.Register(alias, tf);
                    loadedFonts++;
                }
            } else {
                Console.WriteLine($"[OpenTaiko-WASM] Font not found at {p}");
            }
        }
        if (loadedFonts == 0) {
            string fallbackPath = Path.Combine(AppRoot, SkinFontRel);
            if (File.Exists(fallbackPath))
                System.Drawing.FontCache.LoadFile(fallbackPath);
        }

        Directory.SetCurrentDirectory(AppRoot);
        System.Windows.Forms.Application.StartupPath = AppRoot;
        System.Windows.Forms.Application.ExecutablePath = Path.Combine(AppRoot, "OpenTaiko.exe");

        HostInterop.SetHudStatus("OpenTaiko 0.5.2.1 を初期化中...");
        var game = new TJAPlayer3.TJAPlayer3();
        HostExports.GameInstance = game;
        game.BrowserStart();
        HostInterop.SetHudStatus("OpenTaiko 0.5.2.1 — JpnNijiiro (Nijiiro Style) 実行中");
    }
}
