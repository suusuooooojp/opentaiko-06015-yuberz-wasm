# Compatibility Matrix — OpenTaiko 0.5.2.1 + JpnNijiiro Skin (WebAssembly)

検証環境: `.NET 10.0.405` (`browser-wasm` / `wasm-tools` / Emscripten `3.1.56`), ヘッドレス Chrome, `Lang=jp`（`0.5.2.1` の日本語言語コード）, `PreAssetsLoading=0`, 解像度 `1280x720`, フォント `IPAGothic` (`System/JpnNijiiro/Graphics/ipag.ttf`).

対象本体: `OpenTaiko v0.5.2.1`（コミット `4c1bb9b100af847ecd9ee3e23ace039c63bceb8f`）
対象スキン: `JpnNijiiro`（`Name=Nijiiro Style`, `Version=0.5.1`, `Creator=太鼓シミュ配布！(あきら Ch. based on 0.1 by touhou-renren and discord server members)`, `3,085` ファイル）。

## ネイティブサブシステム（全7項目検証済み）

| サブシステム | 状態 | 検証結果 |
|---|---|---|
| WebGL2 (`native/webgl2_bridge.c`) | OK | `OpenGL ES 3.0 (WebGL 2.0 (OpenGL ES 3.0 Chromium)) \| WebKit WebGL` |
| Lua 5.4 (`liblua54.a`, `-fexceptions`) | OK | `Lua 5.4.7 OK (0-based table sum=49)`（プローブ検証済み。`0.5.2.1` 本体は背景に `ScriptBG` を使わずクラシック PNG レイヤーを使用） |
| SQLite3 (`libe_sqlite3.a`) | OK | `SQLite 3.46.1 UTF-8='太鼓'` |
| LMDB (`liblmdb.a` + `native/lmdb_probe.c`) | OK | `LMDB rc=0 LMDB 0.9.33: (May 21, 2024)` |
| SkiaSharp (`2.88.8`) | OK | `SkiaSharp RGBA=(255,0,0,255) HarfBuzz len=5` |
| HarfBuzzSharp (`7.3.0.2`) | OK | `HarfBuzzSharp 7.3.0.2 OK` |
| Web Audio API (`webaudio-bridge.js`) | OK | `state: "running"`（`CSound.t初期化(..., bool)` で `CSoundDeviceWebAudio` と `CSoundTimer` を接続） |

## ステージ・ゲームプレイ検証（`scripts/verify-headless.mjs --play`）

| 機能・ステージ | 状態 | 備考 |
|---|---|---|
| アセットマウント (`assets/manifest.json`) | OK | `3100 / 3100` ファイルマウント完了（`Texture.FromMemory` で WebGL2 アップロード後に `_cpuPixels` を解放して WASM32 ヒープ OOM を防止、4096px 超の画像はリサイズ） |
| 起動 (`00_起動.png`) | OK | テクスチャ読込完了 (`frame=1` → `起動7_完了`) |
| タイトル (`01_タイトル.png`) | OK | `1人プレイ 太鼓をたたいてスタート！` / `2人プレイ あと1コイン` |
| 選曲 (`02_選曲.png`, `songselect_song.png`) | OK | `ナムコオリジナル` 展開、`4+1のそれぞれの未来`（`太鼓 de タイムトラベル00's / cosMo@暴走P feat.初音ミク`）、`OpenTaiko Original` 等（`songsFound: 5`）、文字化け・欠けなし |
| 難易度選択 (`songselect_diff.png`) | OK | `かんたん ★5` / `ふつう ★7` / `むずかしい ★8` / `おに ★10` 日本語表示、虹色ロード画面に曲名・サブタイトルを鮮明表示 |
| 演奏画面 (`03_演奏.png`) | OK | 実 TJA (`4+1のそれぞれの未来.tja`) 読込・上下背景レイヤー・ダンサー・猫ダンサー・どんちゃん・ぷちキャラ・風船音符・魂ゲージ・曲名・ネームプレートを完全描画 |
| 打鍵入力 (`KeyF`/`KeyJ`/`KeyD`/`KeyK`) | OK | `良` 判定エフェクト、`scoreP1: 0 → 127170`, `comboP1: 17`、`Console errors: 0` / `Uncaught exceptions: 0` |
| 日本語表記 (`Lang=jp`) | OK | `IPAGothic` (`@font-face` + `CPrivateFastFont` + `DataStream.WriteRange` → WebGL2 直転送) で文字化け・レイアウト崩れなし |

## 未実装・制限事項（正直な記載）

- **`CLuaScript` / NLua 汎用スクリプト**: `0.5.2.1` は `ScriptBG` を持たないため背景はクラシック PNG レイヤーで描画されます。Lua 5.4 (`liblua54.a`) はリンク済みでプローブ OK ですが、汎用 `CLuaScript` / NLua フルAPI互換は未実装です。
- **`BinaryFormatter`**: .NET 10 で削除されているため、`CEnumSongs.cs` の `songs.db` / `songlist.db` キャッシュ直列化は `#if !BROWSER` で無効化し、毎回ディスク走査を行います。
- **FFmpeg 動画再生 (`CAvi` 等)**: ブラウザ向けに `#if BROWSER` スタブ化しており動画背景は再生されません。
- **Discord RPC**: `#if BROWSER` で no-op スタブ化しています。
- **`HttpListener` / 外部プロセス起動 (`Process`)**: ブラウザ WASM 環境では非対応のため無効化しています。
- **`LoudnessMetadataScanner`**: 未対応です。
- **リロードをまたぐセーブ永続化**: 現在は Emscripten メモリ FS 上で動作し、ページリロードをまたぐ IndexedDB 永続化は未実装です。
- **4096px 超テクスチャのリサイズ**: `JpnNijiiro` に含まれる超大型 PNG（例: `Cloud.png` `13200x1080`, `GoGoSplash.png` `6900x460`, `Purichara.png` `2560x6144`）は WebGL2 `MAX_TEXTURE_SIZE` と WASM32 メモリ保護のためアップロード時に最大 4096px 以内に縮小しています。
- **フォント構成**: 配布アーカイブ同梱の商用/外部フォント（`DF-MaruGothic-Pro-5.otf`, `FOT-大江戸勘亭流 Std E.otf`）はリポジトリに含めず、スキン同梱の `Graphics/ipag.ttf` (`IPAGothic`) を標準使用しています。
