#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
source "$ROOT_DIR/scripts/setup-env.sh"

SRC_DIR="$ROOT_DIR/native/src"
BUILD_DIR="$ROOT_DIR/native/build"
LIB_DIR="$ROOT_DIR/native/lib"
mkdir -p "$SRC_DIR" "$BUILD_DIR" "$LIB_DIR"

echo "[native] Using emcc: $(emcc --version | head -n 1)"

# ------------------------------------------------------------------------------
# 1. Lua 5.4.7 -> liblua54.a (for NLua / KeraLua)
# ------------------------------------------------------------------------------
LUA_VER="5.4.7"
LUA_TAR="$SRC_DIR/lua-${LUA_VER}.tar.gz"
LUA_SRC="$SRC_DIR/lua-${LUA_VER}/src"
if [ ! -d "$LUA_SRC" ]; then
  echo "[native] Downloading Lua ${LUA_VER}..."
  curl -fsSL "https://www.lua.org/ftp/lua-${LUA_VER}.tar.gz" -o "$LUA_TAR"
  tar -xzf "$LUA_TAR" -C "$SRC_DIR"
fi

echo "[native] Building liblua54.a..."
LUA_BUILD="$BUILD_DIR/lua54"
mkdir -p "$LUA_BUILD"
LUA_OBJS=()
for cfile in "$LUA_SRC"/*.c; do
  base="$(basename "$cfile")"
  case "$base" in
    lua.c|luac.c|onelua.c|ldo.c) continue ;;
  esac
  obj="$LUA_BUILD/${base%.c}.o"
  emcc -O2 -fPIC -fexceptions -DLUA_USE_POSIX -DLUA_COMPAT_5_3 -I"$LUA_SRC" -c "$cfile" -o "$obj" &
  LUA_OBJS+=("$obj")
done
em++ -O2 -fPIC -fexceptions -DLUA_USE_POSIX -DLUA_COMPAT_5_3 -I"$LUA_SRC" -c "$ROOT_DIR/native/ldo_wasm.cpp" -o "$LUA_BUILD/ldo.o" &
LUA_OBJS+=("$LUA_BUILD/ldo.o")
wait
rm -f "$LIB_DIR/liblua54.a" "$LIB_DIR/lua54.a"
emar rcs "$LIB_DIR/liblua54.a" "${LUA_OBJS[@]}"
cp "$LIB_DIR/liblua54.a" "$LIB_DIR/lua54.a"
cp "$LIB_DIR/liblua54.a" "$LIB_DIR/lua54.a"
echo "[native] Built $LIB_DIR/liblua54.a & lua54.a ($(stat -c%s "$LIB_DIR/liblua54.a") bytes)"

# ------------------------------------------------------------------------------
# 2. SQLite 3.46.1 amalgamation -> libe_sqlite3.a (for Microsoft.Data.Sqlite.Core)
# ------------------------------------------------------------------------------
SQLITE_ZIP="$SRC_DIR/sqlite-amalgamation-3460100.zip"
SQLITE_SRC="$SRC_DIR/sqlite-amalgamation-3460100"
if [ ! -f "$SQLITE_SRC/sqlite3.c" ]; then
  echo "[native] Downloading SQLite 3.46.1 amalgamation..."
  curl -fsSL "https://www.sqlite.org/2024/sqlite-amalgamation-3460100.zip" -o "$SQLITE_ZIP"
  unzip -q -o "$SQLITE_ZIP" -d "$SRC_DIR"
fi

echo "[native] Building libe_sqlite3.a..."
SQLITE_OBJ="$BUILD_DIR/sqlite3.o"
emcc -O2 -fPIC \
  -DSQLITE_THREADSAFE=0 \
  -DSQLITE_ENABLE_FTS5 \
  -DSQLITE_ENABLE_JSON1 \
  -DSQLITE_ENABLE_RTREE \
  -DSQLITE_ENABLE_COLUMN_METADATA \
  -DSQLITE_ENABLE_SNAPSHOT \
  -DHAVE_USLEEP=1 \
  -I"$SQLITE_SRC" \
  -c "$SQLITE_SRC/sqlite3.c" -o "$SQLITE_OBJ"
rm -f "$LIB_DIR/libe_sqlite3.a" "$LIB_DIR/e_sqlite3.a"
emar rcs "$LIB_DIR/libe_sqlite3.a" "$SQLITE_OBJ"
cp "$LIB_DIR/libe_sqlite3.a" "$LIB_DIR/e_sqlite3.a"
echo "[native] Built $LIB_DIR/e_sqlite3.a ($(stat -c%s "$LIB_DIR/e_sqlite3.a") bytes)"

# ------------------------------------------------------------------------------
# 3. Symas LMDB 0.9.33 -> liblmdb.a + lmdb_probe.o
# ------------------------------------------------------------------------------
LMDB_TAR="$SRC_DIR/LMDB_0.9.33.tar.gz"
LMDB_SRC="$SRC_DIR/lmdb-LMDB_0.9.33/libraries/liblmdb"
if [ ! -d "$LMDB_SRC" ]; then
  echo "[native] Downloading Symas LMDB 0.9.33..."
  curl -fsSL "https://github.com/LMDB/lmdb/archive/refs/tags/LMDB_0.9.33.tar.gz" -o "$LMDB_TAR"
  tar -xzf "$LMDB_TAR" -C "$SRC_DIR"
fi

echo "[native] Building liblmdb.a..."
LMDB_BUILD="$BUILD_DIR/lmdb"
mkdir -p "$LMDB_BUILD"
emcc -O2 -fPIC -DMDB_USE_ROBUST=0 -DMDB_USE_POSIX_MUTEX=1 -DMDB_DSYNC=O_SYNC \
  -I"$LMDB_SRC" -c "$LMDB_SRC/mdb.c" -o "$LMDB_BUILD/mdb.o" &
emcc -O2 -fPIC -DMDB_USE_ROBUST=0 -DMDB_USE_POSIX_MUTEX=1 -DMDB_DSYNC=O_SYNC \
  -I"$LMDB_SRC" -c "$LMDB_SRC/midl.c" -o "$LMDB_BUILD/midl.o" &
wait
rm -f "$LIB_DIR/liblmdb.a"
emar rcs "$LIB_DIR/liblmdb.a" "$LMDB_BUILD/mdb.o" "$LMDB_BUILD/midl.o"
echo "[native] Built $LIB_DIR/liblmdb.a ($(stat -c%s "$LIB_DIR/liblmdb.a") bytes)"

emcc -O2 -fPIC -I"$LMDB_SRC" -c "$ROOT_DIR/native/lmdb_probe.c" -o "$LIB_DIR/lmdb_probe.o"
echo "[native] Built $LIB_DIR/lmdb_probe.o ($(stat -c%s "$LIB_DIR/lmdb_probe.o") bytes)"

# ------------------------------------------------------------------------------
# 4. WebGL2 / GLES3 Context Bridge -> webgl2_bridge.o
# ------------------------------------------------------------------------------
echo "[native] Building webgl2_bridge.o..."
emcc -O2 -fPIC -sFULL_ES3=1 -sMAX_WEBGL_VERSION=2 -sMIN_WEBGL_VERSION=2 \
  -c "$ROOT_DIR/native/webgl2_bridge.c" -o "$LIB_DIR/webgl2_bridge.o"
echo "[native] Built $LIB_DIR/webgl2_bridge.o ($(stat -c%s "$LIB_DIR/webgl2_bridge.o") bytes)"

# ------------------------------------------------------------------------------
# 5. SkiaSharp 2.88.8 (Emscripten 3.1.7) libc++ ABI shim -> skia_compat.o
# ------------------------------------------------------------------------------
echo "[native] Building skia_compat.o..."
em++ -O2 -fPIC -c "$ROOT_DIR/native/skia_compat.cpp" -o "$LIB_DIR/skia_compat.o"
echo "[native] Built $LIB_DIR/skia_compat.o ($(stat -c%s "$LIB_DIR/skia_compat.o") bytes)"

ls -lh "$LIB_DIR"
