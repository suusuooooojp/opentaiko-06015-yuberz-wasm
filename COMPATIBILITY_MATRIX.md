# Compatibility Matrix — OpenTaiko 0.5.2.1 + JpnNijiiro Skin (WebAssembly)

検証環境: `.NET 10.0.405` (`browser-wasm` / `wasm-tools` / Emscripten `3.1.56`), ヘッドレス Chrome, `Lang=jp`（`0.5.2.1` の日本語言語コード）, `SoundDeviceType=0`, `PreAssetsLoading=0`, 解像度 `1280x720`.

対象本体: `OpenTaiko v0.5.2.1`（コミット `4c1bb9b100af847ecd9ee3e23ace039c63bceb8f`）
対象スキン: `JpnNijiiro`（`Name=Nijiiro Style`, `Version=0.5.1`, `Creator=太鼓シミュ配布！(あきら Ch. based on 0.1 by touhou-renren and discord server members)`, `3,085` ファイル）。
同梱フォント（2 種）:
- `FOT-大江戸勘亭流 Std E.otf`（`FontName=FOT-大江戸勘亭流 Std E`）
- `DF-MaruGothic-Pro-5.otf`（`BoxFontName=ＤＦ太丸ゴシック体 Pro-5`）

## ネイティブサブシステム（全 7 項目検証済み）

| サブシステム | 状態 | 検証結果 |
|---|---|---|
| WebGL2 (`native/webgl2_bridge.c`) | OK | `OpenGL ES 3.0 (WebGL 2.0 (OpenGL ES 3.0 Chromium)) \| WebKit WebGL` |
| Lua 5.4 (`liblua54.a`, `-fexceptions`) | OK | `Lua 5.4.7 OK (0-based table sum=49)`（プローブ検証済み。`0.5.2.1` 本体は背景に `ScriptBG` を使わずクラシック PNG レイヤーを使用） |
| SQLite3 (`libe_sqlite3.a`) | OK | `SQLite 3.46.1 UTF-8='太鼓'` |
| LMDB (`liblmdb.a` + `native/lmdb_probe.c`) | OK | `LMDB rc=0 LMDB 0.9.33: (May 21, 2024)` |
| SkiaSharp (`2.88.8`) | OK | `SkiaSharp RGBA=(255,0,0,255) HarfBuzz len=5` |
| HarfBuzzSharp (`7.3.0.2`) | OK | `HarfBuzzSharp 7.3.0.2 OK` |
| Web Audio API (`webaudio-bridge.js`) | OK | `state: "running"`（`SoundDeviceType=0` + `CSoundDeviceWebAudio` / `CSoundTimer` を接続） |

## ステージ・ゲームプレイ検証（`node scripts/verify-headless.mjs dist/wwwroot /tmp/otk052-verify 180000 --play`）

| 機能・ステージ | 状態 | 備考 |
|---|---|---|
| アセットマウント (`assets/manifest.json`) | OK | `3110 / 3110` ファイルマウント完了（`JpnNijiiro` 3,085 ファイル + 同梱 `.otf` 2 種 + `NamePlate.json` + `Songs/` 全フォルダ + `Config.ini`） |
| 起動 (`00_起動.png`) | OK | テクスチャ読込完了 (`frame=1` → `起動7_完了`) |
| タイトル (`01_タイトル.png`) | OK | `1人プレイ 太鼓をたたいてスタート！` / `2人プレイ あと1コイン` |
| プレイヤー選択 (`title_player_entry.png`) | OK | `どちらの太鼓でつかいますか？` / `ひだり` / `つかわない` / `みぎ`、NamePlate（`配布するぜ！` / `達人` / `太鼓シミュ配布！`）表示 |
| モード選択 (`title_mode_select.png`) | OK | `演奏ゲーム`（`すきな曲や、むずかしさを えらんであそべるよ！`）/ `段位道場` / `太鼓タワー` |
| 選曲 (`02_選曲.png`, `songselect_song.png`) | OK | 全ジャンル表示（`songsFound: 13`）、`ナムコオリジナル` → `4+1のそれぞれの未来`（`太鼓 de タイムトラベル00's / cosMo@暴走P feat.初音ミク`、`かんたん ★5` / `ふつう ★7` / `むずかしい ★8` / `おに ★10`）文字化け・透明抜けなし |
| ロード画面 (`songselect_diff.png`) | OK | 虹色ロード画面に曲名・サブタイトルを鮮明表示 |
| 演奏画面 (`03_演奏.png`, `gameplay_start.png`) | OK | 実 TJA (`4+1のそれぞれの未来.tja`) 読込・上下背景レイヤー・ダンサー・猫ダンサー・どんちゃん・ぷちキャラ・魂ゲージ・曲名・ネームプレートを完全描画 |
| 打鍵入力 (`gameplay_after_hits.png`) | OK | `KeyF`/`KeyJ`/`KeyD`/`KeyK` で `良` 判定エフェクト、`10 コンボ` 表示、`scoreP1: 0 → 119030`, `comboP1: 11`、`Console errors: 0` / `Uncaught exceptions: 0` |
| 日本語・動的テキスト (`Lang=jp`) | OK | 同梱 `.otf` 2 種を `System.Drawing.FontCache` にプリロード＆日本語名エイリアス登録 + `SlimDXShims.cs` の `DataRectangle` / `DataStream.WriteRange(IntPtr, int)` / `LockRectangle` で WebGL2 へ転送 |

## 未実装・制限事項・比較環境について（正直な記載）

- **Windows 実機 (`OpenTaiko.exe` / Direct3D9) との並列比較不可**: 検証環境は Linux サンドボックス（ヘッドレス Chrome）のため、Windows 版 `OpenTaiko.exe`（Direct3D9 / DirectSound / DirectInput）を直接並べて実行・ピクセル比較することはできません。描画結果・座標・フォントの目視確認は WASM 版スクリーンショット単体で実施しています。
- **`CLuaScript` / NLua 汎用スクリプト**: `0.5.2.1` は `ScriptBG` を持たないため背景はクラシック PNG レイヤーで描画されます。Lua 5.4 (`liblua54.a`) はリンク済みでプローブ OK ですが、汎用 `CLuaScript` / NLua フル API 互換は未実装です。
- **`BinaryFormatter`**: .NET 10 で削除されているため、`CEnumSongs.cs` の `songs.db` / `songlist.db` キャッシュ直列化は `#if !BROWSER` で無効化し、毎回ディスク走査を行います。
- **FFmpeg 動画再生 (`CAvi` 等)**: ブラウザ向けに `#if BROWSER` スタブ化しており動画背景は再生されません。
- **Discord RPC**: `#if BROWSER` で no-op スタブ化しています。
- **`HttpListener` / 外部プロセス起動 (`Process`)**: ブラウザ WASM 環境では非対応のため無効化しています。
- **`LoudnessMetadataScanner`**: 未対応です。
- **ネームプレート描画の位置調整**: 同梱 `.otf` フォントと SkiaSharp メトリクスの差異により、ネームプレート枠内で称号・段位・名前テキストがわずかに下寄り・詰まり気味に表示される箇所があります（文字化け・透明抜けはありません）。
