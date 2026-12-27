#!/usr/bin/env bash
# Publishes the app (AOT, trimmed, precompressed). Needs: dotnet workload install wasm-tools. "AOT=false": quicker, for browser.mjs only.
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf publish Shell/obj/Release
dotnet publish Shell -c Release -o publish -nologo -v q -p:DisableTransitiveProjectReferences=false -p:RunAOTCompilation="${AOT:-true}"
compgen -G 'publish/wwwroot/_framework/Contributions.Domain.*.wasm' > /dev/null || { echo "Contributions.Domain is missing"; exit 1; }
