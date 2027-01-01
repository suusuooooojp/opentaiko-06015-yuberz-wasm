#!/usr/bin/env bash
set -euo pipefail

# OpenTaiko 0.5.2.1 (commit 4c1bb9b100af847ecd9ee3e23ace039c63bceb8f) を取得
ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
TARGET="$ROOT_DIR/OpenTaiko-0.5.2.1"
REPO_URL="https://github.com/0auBSQ/OpenTaiko.git"
TAG="v0.5.2.1"

if [ -d "$TARGET/.git" ]; then
  echo "[fetch-sources] OpenTaiko-0.5.2.1 already present at $TARGET"
else
  echo "[fetch-sources] Cloning $REPO_URL (tag $TAG) -> $TARGET"
  git clone --depth 1 --branch "$TAG" "$REPO_URL" "$TARGET"
fi

echo "[fetch-sources] HEAD: $(git -C "$TARGET" rev-parse HEAD)"
