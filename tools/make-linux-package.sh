#!/usr/bin/env bash
# Builds the Linux folder of ReD_LIne: the native Linux launcher beside the Windows engine and its DLLs.
# Usage: tools/make-linux-package.sh <a Windows install folder of ReD_LIne> <output folder>
# The Windows folder is the one holding ReD_LIne-engine.exe, D3D12Core.dll and the upscaler DLLs.
set -euo pipefail
from="${1:?give the Windows install folder (with ReD_LIne-engine.exe)}"
out="${2:?give the output folder}"
here="$(cd "$(dirname "$0")/.." && pwd)"
launcher="$here/build/redline-v131-linux/ReD_LIne"
[ -f "$launcher" ] || { echo "build the Linux launcher first (dotnet publish -r linux-x64)"; exit 1; }
[ -f "$from/ReD_LIne-engine.exe" ] || { echo "no ReD_LIne-engine.exe in $from"; exit 1; }
mkdir -p "$out"
cp "$launcher" "$out/ReD_LIne"
chmod +x "$out/ReD_LIne"
# The engine and what it loads: every DLL and exe of the Windows folder, the shader replacements if present.
for f in "$from"/*.dll "$from"/ReD_LIne-engine.exe; do [ -f "$f" ] && cp "$f" "$out/"; done
[ -d "$from/shader-replace" ] && cp -r "$from/shader-replace" "$out/"
cp "$here/UniLauncher/LINUX.md" "$out/README-LINUX.md"
echo "Linux package in $out (start ./ReD_LIne)"
