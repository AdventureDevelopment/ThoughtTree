#!/usr/bin/env bash
# offline-build.sh <repository> <work folder> <service-worker.published.js of "dotnet new blazorwasm --pwa">
# Publishes a copy of the app with that service worker to <work folder>/v1, then again to v2 with a square capture button
# (a change in the styles of one feature). The app itself has no service worker yet.
set -eu
repository=$1; work=$2; worker=$(realpath "$3"); source=$work/source
mkdir -p "$source"
(cd "$repository"; tar c --exclude=bin --exclude=obj src eng Directory.* global.json) | tar x -C "$source"
cd "$source"; client=src/ThoughtTree.Client
sed 's#/\\.woff\$/#/\\.woff2?$/#' "$worker" > $client/wwwroot/service-worker.published.js; echo > $client/wwwroot/service-worker.js
python3 - $client/ThoughtTree.Client.csproj <<'P'
import sys
path = sys.argv[1]; text = open(path).read()
text = text.replace('</OverrideHtmlAssetPlaceholders>', '</OverrideHtmlAssetPlaceholders>\n    <ServiceWorkerAssetsManifest>service-worker-assets.js</ServiceWorkerAssetsManifest>', 1)
text = text.replace('\n</Project>', '\n  <ItemGroup>\n    <ServiceWorker Include="wwwroot/service-worker.js" PublishedContent="wwwroot/service-worker.published.js" />\n  </ItemGroup>\n</Project>')
open(path, 'w').write(text)
P
bash eng/deploy/publish-client.sh "$work/v1"
sed -i 's/border-radius: 50%;/border-radius: var(--radius);/' $(grep -rl 'border-radius: 50%' $client --include=*.css --exclude-dir=obj --exclude-dir=bin)
bash eng/deploy/publish-client.sh "$work/v2"
