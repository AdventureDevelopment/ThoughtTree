#!/usr/bin/env bash
# Publishes the app (AOT, trimmed, precompressed). Needs: dotnet workload install wasm-tools.
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf publish
dotnet publish Shell -c Release -o publish -nologo -v q
