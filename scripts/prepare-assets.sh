#!/usr/bin/env bash
set -euo pipefail

PORT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SKIN_NAME="JpnNijiiro"
DEFAULT_SKIN_SRC="/workspace/downloads/v052/skin-extracted/OpenTaiko1/${SKIN_NAME}"
SKIN_SRC="${JPNNIJIIRO_SKIN_DIR:-$DEFAULT_SKIN_SRC}"
V052_PKG="/workspace/downloads/v052/extracted/OpenTaiko/OpenTaiko0-5-2-1"
OUT_DIR="${PORT_DIR}/dist/wwwroot/assets"

if [[ ! -d "${SKIN_SRC}" ]]; then
    echo "[prepare-assets] ERROR: Skin directory not found: ${SKIN_SRC}" >&2
    exit 1
fi

echo "[prepare-assets] Staging OpenTaiko 0.5.2.1 + ${SKIN_NAME} assets into ${OUT_DIR} ..."
rm -rf "${OUT_DIR}"
mkdir -p "${OUT_DIR}/System" "${OUT_DIR}/Songs"

# JpnNijiiro skin (太鼓シミュ配布！ modified Nijiiro Style)
cp -a "${SKIN_SRC}" "${OUT_DIR}/System/${SKIN_NAME}"

# NamePlate.json from the user's OpenTaiko0-5-2-1 package (if available)
if [[ -f "${V052_PKG}/NamePlate.json" ]]; then
    cp -f "${V052_PKG}/NamePlate.json" "${OUT_DIR}/NamePlate.json"
fi

# Real playable song from the user's OpenTaiko0-5-2-1 package (6ナムコオリジナル/4+1のそれぞれの未来)
if [[ -d "${V052_PKG}/Songs/6ナムコオリジナル" ]]; then
    cp -a "${V052_PKG}/Songs/6ナムコオリジナル" "${OUT_DIR}/Songs/6ナムコオリジナル"
fi

# Real bundled OpenTaiko Original songs (.tja + .ogg) if present
OPENTAIKO_ORIG="${PORT_DIR}/OpenTaiko-0.5.4/Test/Songs/08 OpenTaiko Original"
if [[ -d "${OPENTAIKO_ORIG}" ]]; then
    GENRE_DST="${OUT_DIR}/Songs/08 OpenTaiko Original"
    mkdir -p "${GENRE_DST}"
    if [[ -f "${OPENTAIKO_ORIG}/box.def" ]]; then
        cp -f "${OPENTAIKO_ORIG}/box.def" "${GENRE_DST}/box.def"
    fi
    for song in "Startup Parade!" "Summer Overload!" "Athazagoraphobia"; do
        if [[ -d "${OPENTAIKO_ORIG}/${song}" ]]; then
            cp -a "${OPENTAIKO_ORIG}/${song}" "${GENRE_DST}/${song}"
        fi
    done
fi

# Generate Config.ini (UTF-8, Lang=jp for OpenTaiko 0.5.2.1, PreAssetsLoading=0, default Don/Kat keys)
cat > "${OUT_DIR}/Config.ini" <<'EOF'
;-------------------
; OpenTaiko 0.5.2.1 WASM Configuration (JpnNijiiro)
;-------------------
[System]
Version=0.5.2
SkinPath=JpnNijiiro/
Lang=jp
PreAssetsLoading=0
WindowWidth=1280
WindowHeight=720
FullScreen=0
VSyncWait=0
EnableCountDownTimer=1
SendDiscordPlayingInformation=0
FontName=IPAGothic
BoxFontName=IPAGothic
TJAPath=./Songs/
AutoPlay=0
FastRender=1
ShowDebugStatus=0
UseLivePlay=0
PlaySpeed=20
SoundDeviceType=3
BGAlpha=100

[Log]
OutputLog=1

[DrumsKeyAssign]
LeftRed=K015
RightRed=K019
LeftBlue=K013
RightBlue=K020
LeftRed2P=K011
RightRed2P=K023
LeftBlue2P=K010
RightBlue2P=K024
EOF

# Generate assets/manifest.json for MEMFS mounting
OUT_DIR="${OUT_DIR}" python3 - <<'PY'
import json, os
root = os.environ["OUT_DIR"]
files = []
for dirpath, dirnames, filenames in os.walk(root):
    dirnames.sort()
    for fn in sorted(filenames):
        if fn == "manifest.json":
            continue
        full = os.path.join(dirpath, fn)
        rel = os.path.relpath(full, root).replace(os.sep, "/")
        files.append(rel)
manifest = {"root": "/opentaiko", "files": files}
with open(os.path.join(root, "manifest.json"), "w", encoding="utf-8") as f:
    json.dump(manifest, f, ensure_ascii=False)
print(f"[prepare-assets] Wrote manifest.json with {len(files)} files.")
PY
