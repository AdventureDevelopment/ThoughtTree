#!/usr/bin/env bash
# Rebuilds every committed JavaScript bundle listed in eng/js-bundles.txt from its locked packages and fails on any
# byte of difference (ADR-050: the shipped code comes only from the lock file).
set -euo pipefail
cd "$(dirname "$0")/.."

grep -v '^#' eng/js-bundles.txt | while read -r folder; do
  [ -n "$folder" ] || continue
  echo "== Bundle: $folder"
  (cd "$folder" && npm ci --ignore-scripts --no-audit --no-fund && node build.mjs --check)
done
