#!/usr/bin/env bash
# Copies the PNG screenshots the UI specifications saved into <site>/screenshots/ and writes one index page that
# shows them all, so a pull request's preview carries them (ADR-094). The page has no script and no inline style,
# so the site's Content-Security-Policy (ADR-045) applies unchanged. Does nothing if there are no screenshots.
# Usage: eng/deploy/add-screenshots.sh <screenshots-folder> <site-folder>
set -euo pipefail

source="${1:?usage: add-screenshots.sh <screenshots-folder> <site-folder>}"
site="${2:?usage: add-screenshots.sh <screenshots-folder> <site-folder>}"

shopt -s nullglob
shots=("$source"/*.png)
if [ "${#shots[@]}" -eq 0 ]; then
  echo "No screenshots in $source; the preview carries none."
  exit 0
fi

mkdir -p "$site/screenshots"
cp "${shots[@]}" "$site/screenshots/"
{
  echo '<!doctype html>'
  echo '<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">'
  echo '<title>Screenshots of the UI specifications</title></head><body>'
  echo '<h1>Screenshots of the UI specifications</h1>'
  for shot in "${shots[@]}"; do
    name=$(basename "$shot" .png)
    echo "<figure><figcaption>$name</figcaption><img src=\"$name.png\" alt=\"$name\" width=\"360\" loading=\"lazy\"></figure>"
  done
  echo '</body></html>'
} > "$site/screenshots/index.html"
echo "Added ${#shots[@]} screenshots and screenshots/index.html to $site"
