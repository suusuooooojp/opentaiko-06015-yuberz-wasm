import { dotnet } from "./_framework/dotnet.js";
import * as webaudio from "./webaudio-bridge.js";

const statusEl = document.getElementById("status");
const canvas = document.getElementById("canvas");

function setStatus(msg) {
  if (statusEl) statusEl.textContent = msg;
  console.log("[OpenTaiko-WASM]", msg);
}

window.__otkStatus = {
  phase: "booting",
  ready: false,
  gameState: null,
  assetsMounted: 0,
  assetsTotal: 0,
  errors: [],
  checks: {},
};

function ensureDir(FS, dirPath) {
  const parts = dirPath.split("/").filter(Boolean);
  let cur = "";
  for (const p of parts) {
    cur += "/" + p;
    try {
      FS.mkdir(cur);
    } catch (_) {
      // already exists
    }
  }
}

async function mountAssetManifest(Module) {
  const FS = Module?.FS;
  if (!FS) {
    console.warn("[OpenTaiko-WASM] Emscripten FS not exposed; skipping asset mount.");
    return;
  }
  let manifest;
  try {
    const res = await fetch("./assets/manifest.json", { cache: "no-store" });
    if (!res.ok) {
      console.log("[OpenTaiko-WASM] No ./assets/manifest.json found (" + res.status + ") — running subsystem verification mode.");
      return;
    }
    manifest = await res.json();
  } catch (err) {
    console.log("[OpenTaiko-WASM] Asset manifest fetch skipped:", err.message || err);
    return;
  }

  const files = Array.isArray(manifest?.files) ? manifest.files : [];
  if (files.length === 0) return;

  const root = manifest.root || "/opentaiko";
  ensureDir(FS, root);
  window.__otkStatus.assetsTotal = files.length;
  setStatus(`アセット読込中: 0/${files.length} (JpnNijiiro — Nijiiro Style)...`);

  const concurrency = 16;
  let idx = 0;
  let mounted = 0;

  async function worker() {
    while (idx < files.length) {
      const i = idx++;
      const rel = files[i];
      const url = "./assets/" + rel.split("/").map(encodeURIComponent).join("/");
      try {
        const res = await fetch(url);
        if (!res.ok) {
          console.warn(`[assets] HTTP ${res.status} for ${rel}`);
          continue;
        }
        const buf = new Uint8Array(await res.arrayBuffer());
        const dest = `${root}/${rel}`;
        const slash = dest.lastIndexOf("/");
        if (slash > 0) ensureDir(FS, dest.slice(0, slash));
        FS.writeFile(dest, buf);
        mounted++;
        window.__otkStatus.assetsMounted = mounted;
        if (mounted % 100 === 0 || mounted === files.length) {
          setStatus(`アセット読込中: ${mounted}/${files.length}...`);
        }
      } catch (err) {
        console.warn(`[assets] Failed to mount ${rel}:`, err);
      }
    }
  }

  await Promise.all(Array.from({ length: Math.min(concurrency, files.length) }, () => worker()));
  console.log(`[OpenTaiko-WASM] Mounted ${mounted}/${files.length} assets under ${root}`);
}

try {
  setStatus("Web Audio API ブリッジを初期化中...");
  const waInfo = webaudio.waInit();
  window.__otkStatus.checks.webaudio = waInfo;

  setStatus(".NET 10 browser-wasm ランタイムを起動中...");
  let emModule = null;
  const { setModuleImports, getAssemblyExports, getConfig, runMain, Module: dotnetModule } = await dotnet
    .withDiagnosticTracing(false)
    .withConfig({
      environmentVariables: {
        DOTNET_CLI_TELEMETRY_OPTOUT: "1",
      },
    })
    .withModuleConfig({
      canvas,
      print: (txt) => console.log("[wasm]", txt),
      printErr: (txt) => {
        console.error("[wasm-err]", txt);
        window.__otkStatus.errors.push(String(txt));
      },
      onRuntimeInitialized: function () {
        emModule = this;
      },
    })
    .create();

  setModuleImports("webaudio-bridge.js", {
    waGetState: () => webaudio.waGetState(),
    waGetCurrentTimeMs: () => webaudio.waGetCurrentTimeMs(),
    waSetMasterVolume: (vol) => webaudio.waSetMasterVolume(vol),
    waSetGroupVolume: (g, vol) => webaudio.waSetGroupVolume(g, vol),
    waDecodeAudio: (bytes, g) => webaudio.waDecodeAudio(bytes, g),
    waRegisterAndDecode: (bytes, g) => webaudio.waRegisterAndDecode(bytes, g),
    waGetDurationMs: (id) => webaudio.waGetDurationMs(id),
    waPlay: (id, fromStart, loop) => webaudio.waPlay(id, fromStart, loop),
    waStop: (id) => webaudio.waStop(id),
    waPause: (id) => webaudio.waPause(id),
    waSetVolume: (id, vol) => webaudio.waSetVolume(id, vol),
    waSetPan: (id, pan) => webaudio.waSetPan(id, pan),
    waSetPlaybackRate: (id, rate) => webaudio.waSetPlaybackRate(id, rate),
    waGetPositionMs: (id) => webaudio.waGetPositionMs(id),
    waIsPlaying: (id) => webaudio.waIsPlaying(id),
    waDispose: (id) => webaudio.waDispose(id),
  });

  setModuleImports("host-bridge.js", {
    setHudStatus: (text) => setStatus(text),
    reportChecksJson: (json) => {
      try {
        const parsed = JSON.parse(json);
        window.__otkStatus.checks = { ...window.__otkStatus.checks, ...parsed };
        window.__otkStatus.ready = Boolean(parsed.allPassed);
        window.__otkStatus.phase = parsed.allPassed ? "ready" : "degraded";
        console.log("[OpenTaiko-WASM] Checks:", parsed);
      } catch (e) {
        console.error("Failed to parse checks JSON", e);
      }
    },
    reportGameStateJson: (json) => {
      try {
        const parsed = JSON.parse(json);
        window.__otkStatus.gameState = parsed;
        if (parsed.ok) window.__otkStatus.phase = "running";
        else window.__otkStatus.phase = "game_error";
        console.log("[OpenTaiko-WASM] GameState:", parsed);
      } catch (e) {
        console.error("Failed to parse game state JSON", e);
      }
    },
    getCanvasSize: () => `${canvas.width}x${canvas.height}`,
    fetchBinaryAsset: async (url) => {
      const res = await fetch(url);
      if (!res.ok) throw new Error(`HTTP ${res.status} for ${url}`);
      return new Uint8Array(await res.arrayBuffer());
    },
  });

  const config = getConfig();
  const exports = await getAssemblyExports(config.mainAssemblyName);
  window.__otkExports = exports;

  const activeModule = dotnetModule || emModule || globalThis.getDotnetRuntime?.(0)?.Module || globalThis.Module;
  await mountAssetManifest(activeModule);

  window.addEventListener("keydown", (e) => {
    if (["ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight", "Space"].includes(e.code)) {
      e.preventDefault();
    }
    if (exports?.OpenTaikoWasm?.HostExports?.OnKeyEvent) {
      exports.OpenTaikoWasm.HostExports.OnKeyEvent(e.code, true, e.repeat);
    }
  });
  window.addEventListener("keyup", (e) => {
    if (exports?.OpenTaikoWasm?.HostExports?.OnKeyEvent) {
      exports.OpenTaikoWasm.HostExports.OnKeyEvent(e.code, false, false);
    }
  });

  setStatus("OpenTaiko 0.5.2.1 WASM を実行中...");
  await runMain(config.mainAssemblyName, []);

  if (exports?.OpenTaikoWasm?.HostExports?.TickFrame) {
    let last = performance.now();
    const loop = (now) => {
      const dt = Math.min(0.1, (now - last) / 1000.0);
      last = now;
      try {
        exports.OpenTaikoWasm.HostExports.TickFrame(now, dt);
      } catch (err) {
        let xmsg = ""; try { if (typeof err === "number" && runtime?.getModule) xmsg = runtime.getModule().getExceptionMessage?.(err); } catch {} console.error("[TickFrame]", err, "xmsg=", xmsg, "status=", err?.status, "msg=", err?.message, "stack=", err?.stack);
        window.__otkStatus.errors.push(String(err));
        window.__otkStatus.phase = "game_error";
        return;
      }
      requestAnimationFrame(loop);
    };
    requestAnimationFrame(loop);
  }
} catch (err) {
  console.error("[OpenTaiko-WASM] Fatal boot error:", err);
  setStatus(`起動エラー: ${err.message || err}`);
  window.__otkStatus.phase = "error";
  window.__otkStatus.errors.push(String(err));
}
