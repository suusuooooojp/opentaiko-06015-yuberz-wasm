#!/usr/bin/env bash
set -euo pipefail

PORT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OPENTAIKO_TEST="${PORT_DIR}/OpenTaiko-0.5.4/Test"
SKIN_NAME="あきら Ch.'s OpenTaiko Nijiiro Skin"
DEFAULT_SKIN_SRC="/workspace/downloads/akira-extracted/${SKIN_NAME}"
SKIN_SRC="${AKIRA_SKIN_DIR:-$DEFAULT_SKIN_SRC}"
OUT_DIR="${PORT_DIR}/dist/wwwroot/assets"

if [[ ! -d "${SKIN_SRC}" ]]; then
    echo "[prepare-assets] ERROR: Skin directory not found: ${SKIN_SRC}" >&2
    exit 1
fi
if [[ ! -d "${OPENTAIKO_TEST}" ]]; then
    echo "[prepare-assets] ERROR: OpenTaiko Test directory not found: ${OPENTAIKO_TEST}" >&2
    exit 1
fi

echo "[prepare-assets] Staging assets into ${OUT_DIR} ..."
rm -rf "${OUT_DIR}"
mkdir -p "${OUT_DIR}/System" "${OUT_DIR}/Songs"

# Core runtime files from OpenTaiko 0.5.4 Test/
cp -f "${OPENTAIKO_TEST}/BGScriptAPI.lua" "${OUT_DIR}/BGScriptAPI.lua"
cp -a "${OPENTAIKO_TEST}/Databases" "${OUT_DIR}/Databases"
cp -a "${OPENTAIKO_TEST}/Global" "${OUT_DIR}/Global"

# Akira Ch.'s OpenTaiko Nijiiro Skin
cp -a "${SKIN_SRC}" "${OUT_DIR}/System/${SKIN_NAME}"

# Real bundled OpenTaiko Original songs (.tja + .ogg)
GENRE_SRC="${OPENTAIKO_TEST}/Songs/08 OpenTaiko Original"
GENRE_DST="${OUT_DIR}/Songs/08 OpenTaiko Original"
mkdir -p "${GENRE_DST}"
if [[ -f "${GENRE_SRC}/box.def" ]]; then
    cp -f "${GENRE_SRC}/box.def" "${GENRE_DST}/box.def"
fi
for song in "Startup Parade!" "Summer Overload!" "Athazagoraphobia"; do
    if [[ -d "${GENRE_SRC}/${song}" ]]; then
        cp -a "${GENRE_SRC}/${song}" "${GENRE_DST}/${song}"
    fi
done

# Generate Config.ini (UTF-8, Lang=ja, PreAssetsLoading=0, default Don/Kat keys)
cat > "${OUT_DIR}/Config.ini" <<'EOF'
;-------------------
; OpenTaiko 0.5.4 WASM Configuration
;-------------------
[System]
SkinPath=あきら Ch.'s OpenTaiko Nijiiro Skin/
Lang=ja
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
