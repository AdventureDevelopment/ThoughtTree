#!/usr/bin/env bash
# Publishes the app (AOT, trimmed, precompressed). Needs: dotnet workload install wasm-tools.
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf publish Shell/obj/Release
dotnet publish Shell -c Release -o publish -nologo -v q -p:DisableTransitiveProjectReferences=false
compgen -G 'publish/wwwroot/_framework/Contributions.Domain.*.wasm' > /dev/null || { echo "Contributions.Domain is missing"; exit 1; }
