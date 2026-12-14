#!/usr/bin/env bash
# Spike preview (.github/workflows/preview-build.yml on main): publishes the app exactly as its own preview does
# (eng/deploy/publish-client.sh: the app's staticwebapp.config.json with the import map hash filled in, ADR-045) and
# adds the note editor page under /spike/, so the page is served with the app's own headers. Runs without
# credentials. The bundle and its static sheet are committed (built by build.mjs and generate-css.mjs).
# Usage: spikes/note-editor-device/preview-site.sh <folder>
set -euo pipefail
out=$(realpath -m "${1:?usage: preview-site.sh <folder>}")
here=$(cd "$(dirname "$0")" && pwd)
work=$(mktemp -d)
"$here/../../eng/deploy/publish-client.sh" "$work/app"
mkdir -p "$out"
cp -r "$work/app/wwwroot/." "$out/"
mkdir -p "$out/spike"
cp "$here/page/note-editor.html" "$here/page/note-editor.js" "$here/page/note-editor.css" \
   "$here/page/codemirror.css" "$here/page/csp-watch.js" "$out/spike/"
rm -rf "$work"
echo "Note editor page: /spike/note-editor.html"
