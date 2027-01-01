# OpenTaiko 0.5.2.1 + JpnNijiiro Skin — WebAssembly 移植

**OpenTaiko `0.5.2.1`**（タグ `v0.5.2.1`、コミット `4c1bb9b100af847ecd9ee3e23ace039c63bceb8f`）と **太鼓シミュ配布！氏による `JpnNijiiro`（Nijiiro Style / 座標調整・さらなるニジイロ化スキン）**（あきら Ch. 氏スキンベース）を **.NET 10 (`browser-wasm` / `wasm-tools` / Emscripten 3.1.56)** で WebAssembly 化したポートです。

詳細な動作確認結果・制限事項は [COMPATIBILITY_MATRIX.md](COMPATIBILITY_MATRIX.md) を参照してください。

## 構成

- `FDK.Wasm/` — Direct3D9/SlimDX/SharpDX/WinForms/System.Drawing の WebGL2 / SkiaSharp / HarfBuzzSharp / Web Audio シム層
- `OpenTaiko.Core.Wasm/` — `OpenTaiko-0.5.2.1/TJAPlayer3` を `BuildingAsLibrary=true` でコンパイル
- `OpenTaiko.Wasm/` — WASM ホスト、`wwwroot/index.html`, `wwwroot/style.css`, `wwwroot/webaudio-bridge.js`（同梱 `.otf` 2 種 `FOT-大江戸勘亭流 Std E.otf` / `DF-MaruGothic-Pro-5.otf` を `FontCache` にプリロード）
- `native/` — `webgl2_bridge.c`, `skia_compat.cpp`, `ldo_wasm.cpp`, `lmdb_probe.c`
- `patches/opentaiko-0.5.2.1-browser-wasm.patch` — `OpenTaiko-0.5.2.1` に対する最小限の `#if BROWSER` パッチ（`--ignore-space-at-eol`）
- `scripts/` — 環境構築・ソース取得・パッチ適用・ネイティブビルド・WASM ビルド・アセット準備・ローカル配信・ヘッドレス検証スクリプト
- `docs/` — アクティブなビルド済み WASM 成果物のみ（`assets/` は含めません。展開・起動手順は [docs/README.md](docs/README.md)）

## 再現ビルド手順

```bash
./scripts/setup-env.sh
./scripts/fetch-sources.sh
python3 ./scripts/apply-patches.py
./scripts/build-native.sh
./scripts/build-wasm.sh
# JpnNijiiro スキンおよび配布パッケージ（同梱 .otf 2 種 / NamePlate.json / Songs/）を展開した状態で実行
./scripts/prepare-assets.sh
```

または Docker を使用する場合:

```bash
docker build -t opentaiko-0521-wasm .
```

## ヘッドレス検証

```bash
node scripts/verify-headless.mjs dist/wwwroot /tmp/otk052-verify 180000 --play
```

## 操作キー（デフォルト `[DrumsKeyAssign]`）

- ドン（左 / 右）: `F` / `J`
- カッ（左 / 右）: `D` / `K`
- 決定 / 戻る: `Enter` / `Escape`
- 選曲・難易度カーソル移動: `ArrowLeft` / `ArrowRight`
