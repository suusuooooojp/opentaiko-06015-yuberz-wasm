#!/usr/bin/env node
// Zero-dependency headless Chrome verifier for OpenTaiko 0.5.4 WASM (Node 22 WebSocket + CDP).
import { spawn } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

const PORT = Number(process.env.OTK_PORT || 8765);
const CDP_PORT = Number(process.env.OTK_CDP_PORT || 9222);
const DIST_DIR = path.resolve(process.argv[2] || "dist/wwwroot");
const OUT_DIR = path.resolve(process.argv[3] || "/tmp/otk-verify");
const TIMEOUT_MS = Number(process.argv[4] || 180000);
const DO_PLAY = process.argv.includes("--play");

fs.mkdirSync(OUT_DIR, { recursive: true });

function sleep(ms) {
  return new Promise((r) => setTimeout(r, ms));
}

async function waitForJson(url, timeoutMs = 20000) {
  const start = Date.now();
  while (Date.now() - start < timeoutMs) {
    try {
      const res = await fetch(url);
      if (res.ok) return await res.json();
    } catch (_) {}
    await sleep(250);
  }
  throw new Error(`Timed out waiting for ${url}`);
}

const server = spawn("python3", ["scripts/serve-dist.py", "--dir", DIST_DIR, "--port", String(PORT)], {
  stdio: ["ignore", "pipe", "pipe"],
});
server.stdout.on("data", (d) => process.stdout.write(`[srv] ${d}`));
server.stderr.on("data", (d) => process.stderr.write(`[srv-err] ${d}`));

const chromeBin = fs.existsSync("/usr/bin/google-chrome")
  ? "/usr/bin/google-chrome"
  : "/usr/local/lib/chrome-headless-shell/chrome-headless-shell";

const chromeArgs = [
  "--headless=new",
  "--no-sandbox",
  "--disable-dev-shm-usage",
  "--disable-gpu-sandbox",
  "--use-gl=angle",
  "--use-angle=swiftshader-webgl",
  "--enable-webgl",
  "--enable-unsafe-swiftshader",
  "--ignore-gpu-blocklist",
  "--autoplay-policy=no-user-gesture-required",
  "--window-size=1280,800",
  `--remote-debugging-port=${CDP_PORT}`,
  "about:blank",
];

const chrome = spawn(chromeBin, chromeArgs, { stdio: ["ignore", "ignore", "pipe"] });
chrome.stderr.on("data", (d) => {
  const s = d.toString();
  if (s.includes("ERROR") || s.includes("FATAL")) process.stderr.write(`[chrome] ${s}`);
});

let ws;
let nextId = 1;
const pending = new Map();
const consoleLogs = [];
const consoleErrors = [];
const exceptions = [];

function cdp(method, params = {}) {
  return new Promise((resolve, reject) => {
    const id = nextId++;
    pending.set(id, { resolve, reject, method });
    ws.send(JSON.stringify({ id, method, params }));
  });
}

async function evalJs(expression) {
  const res = await cdp("Runtime.evaluate", { expression, returnByValue: true, awaitPromise: true });
  if (res.exceptionDetails) {
    throw new Error(`JS eval failed: ${res.exceptionDetails.text}`);
  }
  return res.result?.value;
}

async function shot(name) {
  const file = path.join(OUT_DIR, name);
  const res = await cdp("Page.captureScreenshot", { format: "png" });
  fs.writeFileSync(file, Buffer.from(res.data, "base64"));
  console.log(`[shot] ${file}`);
}

async function sendKey(code, key, vk, holdMs = 80) {
  await cdp("Input.dispatchKeyEvent", { type: "keyDown", code, key, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk });
  await sleep(holdMs);
  await cdp("Input.dispatchKeyEvent", { type: "keyUp", code, key, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk });
}

async function run() {
  try {
    const targets = await waitForJson(`http://127.0.0.1:${CDP_PORT}/json/list`, 20000);
    const page = targets.find((t) => t.type === "page") || targets[0];
    if (!page?.webSocketDebuggerUrl) throw new Error("No CDP page target found");

    ws = new WebSocket(page.webSocketDebuggerUrl);
    await new Promise((resolve, reject) => {
      ws.addEventListener("open", resolve, { once: true });
      ws.addEventListener("error", reject, { once: true });
    });

    ws.addEventListener("message", (ev) => {
      const msg = JSON.parse(ev.data.toString());
      if (msg.id && pending.has(msg.id)) {
        const { resolve, reject, method } = pending.get(msg.id);
        pending.delete(msg.id);
        if (msg.error) reject(new Error(`${method}: ${msg.error.message}`));
        else resolve(msg.result);
        return;
      }
      if (msg.method === "Runtime.consoleAPICalled") {
        const txt = (msg.params.args || []).map((a) => a.value ?? a.description ?? "").join(" ");
        consoleLogs.push(`[${msg.params.type}] ${txt}`);
        if (msg.params.type === "error") consoleErrors.push(txt);
        if (txt.includes("[OpenTaiko-WASM]") || txt.includes("[wasm-err]") || txt.includes("[TickFrame]") || txt.includes("[FontCache]") || txt.includes("Checks:") || txt.includes("GameState:")) {
          console.log(`[browser:${msg.params.type}] ${txt.slice(0, 300)}`);
        }
      } else if (msg.method === "Runtime.exceptionThrown") {
        const d = msg.params.exceptionDetails;
        const txt = `${d.text} ${d.exception?.description || ""}`;
        exceptions.push(txt);
        console.error(`[browser-exception] ${txt.slice(0, 400)}`);
      }
    });

    await cdp("Page.enable");
    await cdp("Runtime.enable");
    await cdp("Emulation.setDeviceMetricsOverride", { width: 1280, height: 800, deviceScaleFactor: 1, mobile: false });

    const url = `http://127.0.0.1:${PORT}/index.html`;
    console.log(`[verify] Navigating to ${url}`);
    await cdp("Page.navigate", { url });

    const start = Date.now();
    let lastStage = "";
    let shotCount = 0;
    let checksLogged = false;
    let status = null;

    while (Date.now() - start < TIMEOUT_MS) {
      await sleep(1000);
      try {
        status = await evalJs("window.__otkStatus");
      } catch (_) {
        continue;
      }
      if (!status) continue;

      if (!checksLogged && status.checks && status.checks.webgl2) {
        checksLogged = true;
        console.log("[verify] 7-Subsystem Checks:", JSON.stringify(status.checks));
      }

      if (status.phase === "error" || status.phase === "game_error") {
        console.error("[verify] Fatal error state reached:", JSON.stringify(status));
        await shot("error.png");
        break;
      }

      const gs = status.gameState;
      if (gs && gs.stage && gs.stage !== lastStage) {
        lastStage = gs.stage;
        console.log(`[verify] Stage -> ${gs.stage} (frame=${gs.frame}, phase=${gs.phase}, lang=${gs.lang}, songs=${gs.songsFound})`);
        await sleep(600);
        await shot(`${String(shotCount++).padStart(2, "0")}_${gs.stage}.png`);
      }

      if (gs && gs.frame >= 15 && !DO_PLAY) {
        await sleep(500);
        await shot("final_title.png");
        break;
      }

      if (DO_PLAY && gs && gs.frame >= 10) {
        // Drive from Readme (起動7_完了) -> Title (KeyF to hit 1P) -> Player Entry (ArrowLeft -> ひだり -> KeyF) -> Mode Select -> Song Select -> Gameplay
        if (gs.stage === "起動" && gs.phase === "起動7_完了") {
          await sendKey("Enter", "Enter", 13);
          await sleep(1000);
        } else if (gs.stage === "タイトル") {
          if (!globalThis.__titleStep) globalThis.__titleStep = 0;
          const step = globalThis.__titleStep++;
          if (step === 0) {
            await shot("title_initial.png");
            await sendKey("KeyF", "f", 70);
            await sleep(4200);
          } else if (step === 1) {
            await shot("title_player_entry.png");
            await sendKey("ArrowLeft", "ArrowLeft", 37);
            await sleep(300);
            await sendKey("KeyF", "f", 70);
            await sleep(2500);
          } else if (step === 2) {
            await shot("title_mode_select.png");
            await sendKey("KeyF", "f", 70);
            await sleep(1200);
          } else if (step === 3) {
            await shot("title_after_mode.png");
            await sendKey("Enter", "Enter", 13);
            await sleep(1200);
          } else {
            await sendKey(step % 2 === 0 ? "KeyF" : "Enter", step % 2 === 0 ? "f" : "Enter", step % 2 === 0 ? 70 : 13);
            await sleep(1000);
          }
        } else if (gs.stage === "選曲") {
          if (!globalThis.__songStep) globalThis.__songStep = 0;
          const sstep = globalThis.__songStep++;
          if (sstep === 0) await shot("songselect_initial.png");
          if (gs.currentKind === "BOX") {
            const name = gs.currentSong || "";
            if (name.includes("ナムコ") || (gs.childCount && gs.childCount > 1)) {
              await sendKey("Enter", "Enter", 13);
              await sleep(3500);
            } else {
              await sendKey("ArrowRight", "ArrowRight", 39);
              await sleep(700);
            }
          } else if (gs.currentKind === "BACKBOX" || gs.currentKind === "RANDOM") {
            await sendKey("ArrowRight", "ArrowRight", 39);
            await sleep(900);
          } else if (gs.currentKind === "SCORE") {
            if (!gs.bDiffSelect) {
              await shot("songselect_song.png");
              await sendKey("Enter", "Enter", 13);
              await sleep(2200);
            } else {
              await shot("songselect_diff.png");
              await sendKey("ArrowRight", "ArrowRight", 39);
              await sleep(300);
              await sendKey("ArrowRight", "ArrowRight", 39);
              await sleep(400);
              await shot("songselect_diff_kantan.png");
              await sendKey("Enter", "Enter", 13);
              await sleep(2500);
            }
          } else {
            await sendKey("ArrowRight", "ArrowRight", 39);
            await sleep(900);
          }
        } else if (gs.stage === "曲読み込み") {
          await sleep(1000);
        } else if (gs.stage === "演奏") {
          console.log("[verify] Reached gameplay! Sending Don/Kat drum inputs...");
          await sleep(2500);
          await shot("gameplay_start.png");
          for (let i = 0; i < 60; i++) {
            const keys = [
              ["KeyF", "f", 70],
              ["KeyJ", "j", 74],
              ["KeyD", "d", 68],
              ["KeyK", "k", 75],
            ];
            const [c, k, v] = keys[i % keys.length];
            await sendKey(c, k, v, 35);
            await sleep(75);
          }
          await sleep(500);
          await shot("gameplay_after_hits.png");
          status = await evalJs("window.__otkStatus");
          break;
        }
      }
    }

    await shot("final.png");
    console.log("\n=== VERIFICATION SUMMARY ===");
    console.log("Final phase:", status?.phase);
    console.log("Assets mounted:", status?.assetsMounted, "/", status?.assetsTotal);
    console.log("Checks allPassed:", status?.checks?.allPassed);
    console.log("GameState:", JSON.stringify(status?.gameState));
    console.log("Console errors:", consoleErrors.length);
    console.log("Uncaught exceptions:", exceptions.length);
    fs.writeFileSync(
      path.join(OUT_DIR, "report.json"),
      JSON.stringify({ status, consoleErrors, exceptions, consoleLogsCount: consoleLogs.length }, null, 2),
    );
    fs.writeFileSync(path.join(OUT_DIR, "console.log"), consoleLogs.join("\n"));

    if (exceptions.length > 0 || !status?.checks?.allPassed) {
      process.exitCode = 1;
    }
  } finally {
    try { ws?.close(); } catch (_) {}
    try { chrome.kill("SIGTERM"); } catch (_) {}
    try { server.kill("SIGTERM"); } catch (_) {}
  }
}

run().catch((err) => {
  console.error("[verify] FATAL:", err);
  try { chrome.kill("SIGTERM"); } catch (_) {}
  try { server.kill("SIGTERM"); } catch (_) {}
  process.exit(1);
});
