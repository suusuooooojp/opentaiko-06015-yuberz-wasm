#!/usr/bin/env bash
export DOTNET_ROOT="${DOTNET_ROOT:-/opt/dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1

export EMSDK_PACK_DIR="/opt/dotnet/packs/Microsoft.NET.Runtime.Emscripten.3.1.56.Sdk.linux-x64/10.0.16/tools"
export EMSDK_CACHE_DIR="/opt/dotnet/packs/Microsoft.NET.Runtime.Emscripten.3.1.56.Cache.linux-x64/10.0.16/tools"
export EMSDK_NODE_DIR="/opt/dotnet/packs/Microsoft.NET.Runtime.Emscripten.3.1.56.Node.linux-x64/10.0.16/tools"
export EMSCRIPTEN="$EMSDK_PACK_DIR/emscripten"
export EM_CACHE="${EM_CACHE:-/tmp/otk-emscripten-cache}"
mkdir -p "$EM_CACHE"

HOST_NODE="$(command -v node || true)"
if [ -n "$HOST_NODE" ] && "$HOST_NODE" -e 'console.log(1)' >/dev/null 2>&1; then
  EM_NODE="$HOST_NODE"
else
  EM_NODE="$EMSDK_NODE_DIR/bin/node"
fi

# Generate clean Emscripten config referencing .NET 10's bundled Emscripten 3.1.56 toolchain
export EM_CONFIG="${EM_CONFIG:-/tmp/opentaiko-emscripten.config}"
cat > "$EM_CONFIG" <<EOF
EMSCRIPTEN_ROOT = '$EMSCRIPTEN'
LLVM_ROOT = '$EMSDK_PACK_DIR/bin'
BINARYEN_ROOT = '$EMSDK_PACK_DIR'
NODE_JS = '$EM_NODE'
CACHE = '$EM_CACHE'
COMPILER_ENGINE = NODE_JS
JS_ENGINES = [NODE_JS]
EOF

export PATH="$EMSCRIPTEN:$EMSDK_PACK_DIR/bin:$PATH"
