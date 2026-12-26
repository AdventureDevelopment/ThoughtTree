#!/usr/bin/env bash
# Publishes both apps (AOT, trimmed, precompressed). Needs: dotnet workload install wasm-tools.
set -euo pipefail
cd "$(dirname "$0")/.."
for logic in Own Flux Components; do dotnet build "$logic" -c Release -nologo -v q; done
rm -rf publish
publish() { dotnet publish "$1" -c Release -o "publish/$1" -nologo -v q; }
publish OwnApp & own=$!
publish FluxApp & flux=$!
wait "$own"; wait "$flux"
