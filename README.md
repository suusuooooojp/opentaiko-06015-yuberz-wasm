# OpenTaiko 0.5.4 + あきら Ch. Skin — WebAssembly 移植

**OpenTaiko `0.5.4`**（タグ `v0.5.4`、コミット `875f6589472ccde89c47162354450b39ee4ebfd9`）と **あきら Ch. スキン**（`あきら Ch.'s OpenTaiko Nijiiro Skin`）を **.NET 10 (`browser-wasm` / `wasm-tools` / Emscripten 3.1.56)** で WebAssembly 化したポートです。

詳細な動作確認結果・制限事項は [COMPATIBILITY_MATRIX.md](COMPATIBILITY_MATRIX.md) を参照してください。

## 構成

- `FDK.Wasm/` — Direct3D9/SlimDX/WinForms/System.Drawing の WebGL2 / SkiaSharp / HarfBuzzSharp / Web Audio シム層
- `OpenTaiko.Core.Wasm/` — `OpenTaiko-0.5.4/TJAPlayer3` を `BuildingAsLibrary=true` でコンパイルし、`BrowserLuaBG.cs` 等をリンク
- `OpenTaiko.Wasm/` — WASM ホスト、`wwwroot/index.html`, `wwwroot/style.css`, `wwwroot/webaudio-bridge.js`
- `native/` — `webgl2_bridge.c`, `skia_compat.cpp`, `ldo_wasm.cpp`, `lmdb_probe.c`
- `patches/opentaiko-0.5.4-browser-wasm.patch` — `OpenTaiko-0.5.4` に対する最小限の `#if BROWSER` パッチ（`25 files changed, 357 insertions(+), 53 deletions(-)`、`--ignore-space-at-eol`）
- `scripts/` — 環境構築・ソース取得・パッチ適用・ネイティブビルド・WASM ビルド・アセット準備・ローカル配信・ヘッドレス検証スクリプト
- `docs/` — アクティブなビルド済み WASM 成果物のみ（`assets/` は含めません。展開・起動手順は [docs/README.md](docs/README.md)）

## 再現ビルド手順

```bash
./scripts/setup-env.sh
./scripts/fetch-sources.sh
python3 ./scripts/apply-patches.py
./scripts/build-native.sh
./scripts/build-wasm.sh
# あきら Ch. スキンを /workspace/downloads/akira-extracted/ に展開した状態で実行
./scripts/prepare-assets.sh
```

または Docker を使用する場合:

```bash
docker build -t opentaiko-054-wasm .
```

## ヘッドレス検証

```bash
node scripts/verify-headless.mjs dist/wwwroot /tmp/otk-verify 220000 --play
```

## 操作キー（デフォルト `[DrumsKeyAssign]`）

- ドン（左 / 右）: `F` / `J`
- カッ（左 / 右）: `D` / `K`
- 決定 / 戻る: `Enter` / `Escape`
- 選曲・難易度カーソル移動: `ArrowLeft` / `ArrowRight`
