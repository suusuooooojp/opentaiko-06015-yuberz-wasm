# docs/ — ビルド済み OpenTaiko 0.5.2.1 WASM 成果物

このディレクトリには、`dotnet.js` / `index.html` から参照される **アクティブなビルド済み WASM ファイルのみ** を格納しています。外部アセット（`assets/`、スキン・楽曲・データベース等）はサイズと配布権の都合上 Git リポジトリに含めていません。

## 起動手順（ローカル）

1. **太鼓シミュ配布！氏 `JpnNijiiro`（Nijiiro Style）スキン** のアーカイブ（`OpenTaiko1.zip` 内 `JpnNijiiro` フォルダ）を `cp437 -> cp932` でデコードして展開します。
2. アセットを `docs/assets/` にステージングします（または `scripts/prepare-assets.sh` を実行後、`dist/wwwroot/assets/` を `docs/assets/` へコピー／シンボリックリンクします）。
   ```bash
   ./scripts/prepare-assets.sh
   ln -s "$(pwd)/dist/wwwroot/assets" docs/assets
   ```
   `docs/assets/` に必要な主な内容:
   - `Config.ini`（`Version=0.5.2`, `Lang=jp`, `PreAssetsLoading=0`, `TJAPath=./Songs/`, `SkinPath=JpnNijiiro/`, `WindowWidth=1280`, `WindowHeight=720`, `FontName=IPAGothic`, `BoxFontName=IPAGothic`, `[DrumsKeyAssign]`）
   - `System/JpnNijiiro/`
   - `Songs/`（例: `6ナムコオリジナル/4+1のそれぞれの未来/`, `08 OpenTaiko Original/`）
   - `NamePlate.json`, `manifest.json`
3. COOP/COEP ヘッダー対応のローカルサーバーで配信します:
   ```bash
   python3 scripts/serve-dist.py --dir docs --port 8765
   ```
4. ブラウザで `http://127.0.0.1:8765/` を開きます。
