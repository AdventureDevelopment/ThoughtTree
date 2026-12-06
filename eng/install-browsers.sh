#!/usr/bin/env bash
# Installs Chromium for every Playwright test project, the version each expects, after a Release build.
# Arguments go to "playwright install", for example --with-deps for the system libraries on a fresh runner.
set -euo pipefail
cd "$(dirname "$0")/.."

for script in tests/*/*/bin/Release/*/playwright.ps1; do pwsh "$script" install "$@" chromium; done
