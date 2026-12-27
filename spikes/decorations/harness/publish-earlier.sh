#!/usr/bin/env bash
# Publishes the earlier form (spikes/contributions, unchanged) with this spike's measuring code, so that both are measured alike.
# Usage: publish-earlier.sh <empty folder for the copy, outside the repository>. The build lands in <folder>/contributions/publish/wwwroot.
set -euo pipefail
here="$(cd "$(dirname "$0")/.." && pwd)"
cp "$here"/../Directory.* "$here/../../global.json" "$1"
(cd "$here/.." && git archive HEAD contributions) | tar x -C "$1"
cp "$here/App/Harness/AppHarness.cs" "$1/contributions/App/Harness/"
cp "$here/Shell/Harness/Measurement.cs" "$1/contributions/Shell/Harness/"
"$1/contributions/harness/publish.sh"
