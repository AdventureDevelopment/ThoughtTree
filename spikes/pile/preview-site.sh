#!/usr/bin/env bash
# Spike preview (.github/workflows/preview-build.yml on main): builds the site of this spike into <folder> when a pull
# request changes only this spike (and docs/spikes/). Runs without credentials. AOT, as in the report. The start page is
# /, the app /app.html. The headers are the app's own: its staticwebapp.config.json with this build's import map hash
# filled in, as eng/deploy/publish-client.sh does it (ADR-045). Usage: spikes/pile/preview-site.sh <folder>
set -euo pipefail
out=$(realpath -m "${1:?usage: preview-site.sh <folder>}")
cd "$(dirname "$0")"
export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
dotnet workload install wasm-tools
harness/publish.sh
rm -rf "$out"; mkdir -p "$out"
cp -r publish/wwwroot/. "$out/"
for ending in "" .br .gz; do
  mv "$out/index.html$ending" "$out/app.html$ending"
  mv "$out/start.html$ending" "$out/index.html$ending"
done
cp ../../src/ThoughtTree.Client/wwwroot/staticwebapp.config.json "$out/"
python3 -I - "$out" <<'PY'
import base64, hashlib, pathlib, re, sys

site = pathlib.Path(sys.argv[1])
page = (site / "app.html").read_text(encoding="utf-8")
maps = re.findall(r'<script type="importmap">(.*?)</script>', page, re.S)
if len(maps) != 1:
    sys.exit(f"app.html: expected one import map, found {len(maps)}")
for name in ("index.html", "app.html"):
    text = (site / name).read_text(encoding="utf-8")
    if re.search(r'<script(?![^>]*\ssrc=)(?![^>]*type="importmap")|\son[a-z]+=|\sstyle=|<style', text):
        sys.exit(f"{name}: inline script, handler or style")
digest = "sha256-" + base64.b64encode(hashlib.sha256(maps[0].encode("utf-8")).digest()).decode("ascii")
path = site / "staticwebapp.config.json"
config = path.read_text(encoding="utf-8")
if config.count("{importmap-hash}") != 1:
    sys.exit("staticwebapp.config.json: expected the placeholder {importmap-hash} exactly once")
path.write_text(config.replace("{importmap-hash}", digest), encoding="utf-8")
print(f"Content-Security-Policy: import map hash {digest}")
PY
