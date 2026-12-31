#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
source "$ROOT_DIR/scripts/setup-env.sh"

echo "[build-wasm] Publishing OpenTaiko.Wasm (Release, browser-wasm)..."
dotnet publish "$ROOT_DIR/OpenTaiko.Wasm/OpenTaiko.Wasm.csproj" \
  -c Release \
  -r browser-wasm \
  -o "$ROOT_DIR/dist" \
  -p:EM_CONFIG="$EM_CONFIG" \
  -p:EM_CACHE="$EM_CACHE"

echo "[build-wasm] Published to $ROOT_DIR/dist/wwwroot"
ls -lh "$ROOT_DIR/dist/wwwroot/_framework" | sed -n "1,20p"
