#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf publish
dotnet publish Shell -c Release -o publish -nologo -v q
