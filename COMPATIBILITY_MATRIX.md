# Compatibility Matrix — OpenTaiko 0.5.4 + あきら Ch. Skin (WebAssembly)

検証環境: `.NET 10.0.405` (`browser-wasm` / `wasm-tools` / Emscripten `3.1.56`), ヘッドレス Chrome, `Lang=ja`, `PreAssetsLoading=0`, 解像度 `1280x720`, フォント `IPAGothic` (`Graphics/ipag.ttf`).

## ネイティブサブシステム（全7項目検証済み）

| サブシステム | 状態 | 検証結果 |
|---|---|---|
| WebGL2 (`native/webgl2_bridge.c`) | OK | `OpenGL ES 3.0 (WebGL 2.0 (OpenGL ES 3.0 Chromium)) \| WebKit WebGL`（4引数 `otk_gl_draw_quad_ptr` 経由で Mono WASM interp の最大引数制限を回避） |
| Lua 5.4 (`liblua54.a`, `-fexceptions`) | OK | `Lua 5.4.7 OK (0-based table sum=49)`（NLua 互換 0始まりテーブル） |
| SQLite3 (`libe_sqlite3.a`) | OK | `SQLite 3.46.1 UTF-8='太鼓'` |
| LMDB (`liblmdb.a` + `native/lmdb_probe.c`) | OK | `LMDB rc=0 LMDB 0.9.33: (May 21, 2024)` |
| SkiaSharp (`2.88.8`) | OK | `SkiaSharp RGBA=(255,0,0,255) HarfBuzz len=5` |
| HarfBuzzSharp (`7.3.0.2`) | OK | `HarfBuzzSharp 7.3.0.2 OK` |
| Web Audio API (`webaudio-bridge.js`) | OK | `state: "running"` |

## ステージ・ゲームプレイ検証（`scripts/verify-headless.mjs --play`）

| 機能・ステージ | 状態 | 備考 |
|---|---|---|
| アセットマウント (`assets/manifest.json`) | OK | `3409 / 3409` ファイルマウント完了 |
| 起動 (`00_起動.png`) | OK | `Readme.png` 表示 |
| タイトル (`01_タイトル.png`) | OK | `1人プレイ 太鼓をたたいてスタート！` / `2人プレイ あと1コイン` |
| プレイヤーエントリー / モード選択 (`title_mode_select.png`) | OK | `どちらの太鼓でつかいますか？ ひだり / つかわない / みぎ`、`1P 初心者 新人 プレイヤー1` 正常表示 |
| 選曲 (`02_選曲.png`, `songselect_song.png`) | OK | `OpenTaiko Original` フォルダ展開、`Athazagoraphobia` / `Startup Parade!` / `Summer Overload!` 列挙（`childCount: 5`）、文字切れなし |
| 難易度選択 (`songselect_diff.png`) | OK | `かんたん ★4` / `ふつう ★6` / `むずかしい ★6` / `おに ★8` 日本語表示 |
| 曲読み込み → 演奏 (`03_演奏.png`) | OK | 実 TJA (`Athazagoraphobia.tja`) 読込・レーン・音符（ドン）・魂ゲージ・曲名描画 |
| 打鍵入力 (`KeyF`/`KeyJ`/`KeyD`/`KeyK`) | OK | `scoreP1: 0 → 3980 → 23880`, `comboP1: 6`、魂ゲージ上昇、`Console errors: 0` / `Uncaught exceptions: 0` |
| 日本語表記 (`Lang=ja`) | OK | `IPAGothic`（`@font-face` + `CPrivateFastFont` + SkiaSharp `TextRenderer.MeasureText` + `GraphicsPath.AddString(RectangleF)` 修正済み）で文字化け・欠けなし |

## 未実装・制限事項（正直な記載）

- **演奏中の上下背景レイヤー**: `03_演奏.png` ではレーン・音符・スコア・魂ゲージ・ネームプレート・フッターは正常描画されますが、上下の背景領域は黒表示となります（`ScriptBG.cs` / Lua 背景描画と `0.5.4` スキン構成の差異）。ランタイムエラーは 0 です。
- **`CLuaScript` / NLua 汎用スクリプト**: `ScriptBG` の `setConstValues` / `updateValues` は `BrowserLuaBG.cs` 経由で `liblua54.a` に接続していますが、汎用 `CLuaScript` / NLua フルAPI互換は未実装です。
- **`BinaryFormatter`**: .NET 10 で削除されているため、`CEnumSongs.cs` の `songs.db` / `songlist.db` キャッシュ直列化は `#if !BROWSER` で無効化し、毎回ディスク走査を行います。
- **FFmpeg 動画再生 (`CAvi` 等)**: ブラウザ向けに `#if BROWSER` スタブ化しており動画背景は再生されません。
- **Discord RPC**: `#if BROWSER` で no-op スタブ化しています。
- **`HttpListener` / 外部プロセス起動 (`Process`)**: ブラウザ WASM 環境では非対応のため無効化しています。
- **`LoudnessMetadataScanner`**: 未対応です。
- **リロードをまたぐセーブ永続化**: 現在は Emscripten メモリ FS 上で動作し、ページリロードをまたぐ IndexedDB 永続化は未実装です。
- **あきら Ch. スキンに同梱されない任意アセット**: `Sounds/HitSounds/HitSounds.json` および `Graphics/3_SongSelect/Favorite.png` は存在しないため、`CHitSounds.cs` / `CActSelect曲リスト.cs` / `CAct演奏パネル文字列.cs` で安全なフォールバック／null ガードを入れています。
