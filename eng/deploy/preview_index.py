"""Index page of the open previews, for the main address of the preview site.

Run with `python3 -I` (isolated) from main only, in the preview deploy workflow. Standard library only.

  build --environments FILE --dest FOLDER
      FILE is the JSON list of the preview site's environments ([{"name": "pr12", "hostname": "..."}]) as the Azure
      CLI printed it. For each environment named pr<number> whose pull request is open (GitHub API), the page shows
      the number, the pull request's heading, the preview link, the screenshots link where the preview has a
      screenshots page, and the test section of the description. Writes index.html and staticwebapp.config.json into
      FOLDER (must not exist).

Pull request headings and descriptions are untrusted text: they are cut to a length limit, every character is
HTML-escaped, nothing is rendered as Markdown, and the page holds no link taken from them; its only links are the
preview addresses from Azure and the screenshots path from preview-index.json. The page has no script; its one
inline style is allowed by its hash in the page's own Content-Security-Policy.

Needs GITHUB_REPOSITORY, GITHUB_API_URL and GH_TOKEN (pull-requests: read), as eng/deploy/site_artifact.py.
"""

import argparse
import base64
import hashlib
import html
import json
import pathlib
import re
import sys
import urllib.error
import urllib.request

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import site_artifact  # noqa: E402

SETTINGS = json.loads((pathlib.Path(__file__).resolve().parent / "preview-index.json").read_text(encoding="utf-8"))
MAX_HEADING = 120
MAX_INSTRUCTIONS = 1500
MAX_PROBE_BYTES = 2 * 1024 * 1024
PREVIEW_NAME = re.compile(r"^pr([1-9][0-9]{0,9})$")
PREVIEW_HOST = re.compile(r"^[a-z0-9-]+(\.[a-z0-9-]+)*\.azurestaticapps\.net$")
HTML_COMMENT = re.compile(r"<!--.*?(-->|$)", re.DOTALL)
CONTROL = re.compile(r"[\x00-\x08\x0b-\x1f\x7f]")
STYLE = (
    "body{font-family:system-ui,sans-serif;margin:0 auto;max-width:40rem;padding:1rem;line-height:1.5}"
    "article{border-top:1px solid #8888;padding:.5rem 0}"
    ".steps{white-space:pre-wrap;overflow-wrap:anywhere}"
    "@media (prefers-color-scheme:dark){body{background:#121212;color:#eee}a{color:#9cf}}"
)


def plain(text, limit):
    """Untrusted text as one escaped string: control characters removed, cut to limit characters."""
    text = CONTROL.sub("", (text or "").replace("\r\n", "\n")).strip()
    if len(text) > limit:
        text = text[:limit].rstrip() + "…"
    return html.escape(text, quote=True)


def test_section(description):
    """The text under the test heading of a pull request description, without HTML comments; "" if missing."""
    heading = "## " + SETTINGS["testHeading"]
    lines = (description or "").replace("\r\n", "\n").split("\n")
    starts = [index for index, line in enumerate(lines) if line.strip() == heading]
    if not starts:
        return ""
    section = []
    for line in lines[starts[0] + 1:]:
        if re.match(r"^#{1,2} ", line):
            break
        section.append(line)
    return HTML_COMMENT.sub("", "\n".join(section)).strip()


def style_hash():
    return "sha256-" + base64.b64encode(hashlib.sha256(STYLE.encode("utf-8")).digest()).decode("ascii")


def render(previews):
    """The page for previews: dicts with number, heading, host, screenshots (bool) and instructions (untrusted)."""
    page = html.escape(SETTINGS["pageHeading"], quote=True)
    parts = [
        "<!doctype html>",
        '<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">',
        f"<title>{page}</title><style>{STYLE}</style></head><body>",
        f"<h1>{page}</h1>",
    ]
    if not previews:
        parts.append(f"<p>{html.escape(SETTINGS['noPreviews'], quote=True)}</p>")
    for preview in sorted(previews, key=lambda entry: entry["number"]):
        number = int(preview["number"])
        parts.append("<article>")
        parts.append(f"<h2>#{number} {plain(preview['heading'], MAX_HEADING)}</h2>")
        if PREVIEW_HOST.fullmatch(preview.get("host") or ""):
            address = f"https://{preview['host']}/"
            parts.append(f'<p><a href="{html.escape(address, quote=True)}">{html.escape(address)}</a>')
            if preview.get("screenshots"):
                screenshots = address + SETTINGS["screenshotsPath"].lstrip("/")
                parts.append(f' · <a href="{html.escape(screenshots, quote=True)}">{html.escape(SETTINGS["screenshotsLink"])}</a>')
            parts.append("</p>")
        else:
            parts.append(f"<p>{html.escape(SETTINGS['noAddress'], quote=True)}</p>")
        instructions = plain(preview.get("instructions"), MAX_INSTRUCTIONS)
        if instructions:
            parts.append(f'<div class="steps">{instructions}</div>')
        else:
            parts.append(f"<p>{html.escape(SETTINGS['noInstructions'], quote=True)}</p>")
        parts.append("</article>")
    parts.append("</body></html>")
    return "\n".join(parts) + "\n"


def config():
    """Static Web Apps configuration of the index: no script, the one inline style by its hash (ADR-045)."""
    policy = (f"default-src 'self'; script-src 'none'; style-src '{style_hash()}'; img-src 'self'; "
              "object-src 'none'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'")
    return {
        "globalHeaders": {
            "Content-Security-Policy": policy,
            "Referrer-Policy": "no-referrer",
            "X-Content-Type-Options": "nosniff",
        },
        "routes": [
            {"route": "/.auth/login/github", "statusCode": 404},
            {"route": "/.auth/login/aad", "statusCode": 404},
        ],
    }


def _get(url):
    """GET without following redirects (a redirect answers None), so a preview cannot send the probe elsewhere."""
    request = urllib.request.Request(url, headers={"User-Agent": "preview-index"})
    opener = urllib.request.build_opener(site_artifact._NoRedirect)
    try:
        with opener.open(request, timeout=20) as response:
            return response.status, response.read(MAX_PROBE_BYTES)
    except (urllib.error.URLError, TimeoutError):
        return None, b""


def has_screenshots(host, get=_get):
    """Whether the preview serves its own screenshots page, asked only over https of its own Static Web Apps host;
    a site that rewrites unknown paths to its start page answers 200 there too, so the page must differ from it."""
    if not PREVIEW_HOST.fullmatch(host or "") or not SETTINGS["screenshotsPath"].startswith("/"):
        return False
    status, page = get(f"https://{host}{SETTINGS['screenshotsPath']}")
    if status != 200:
        return False
    _, start = get(f"https://{host}/")
    return page != start


def previews(environments, api=site_artifact._api, probe=has_screenshots):
    found = []
    for environment in environments:
        match = PREVIEW_NAME.fullmatch(str(environment.get("name") or ""))
        if not match:
            continue
        pull = api(f"/pulls/{match.group(1)}")
        if pull.get("state") != "open":
            continue
        host = str(environment.get("hostname") or "")
        found.append({
            "number": int(match.group(1)),
            "heading": str(pull.get("title") or ""),
            "host": host,
            "screenshots": bool(PREVIEW_HOST.fullmatch(host)) and probe(host),
            "instructions": test_section(str(pull.get("body") or "")),
        })
    return found


def build(args):
    dest = pathlib.Path(args.dest)
    if dest.exists():
        site_artifact.fail(f"{dest} exists already")
    environments = json.loads(pathlib.Path(args.environments).read_text(encoding="utf-8"))
    if not isinstance(environments, list):
        site_artifact.fail("the environment list is not a JSON list")
    entries = previews(environments)
    dest.mkdir(parents=True)
    (dest / "index.html").write_text(render(entries), encoding="utf-8")
    (dest / "staticwebapp.config.json").write_text(json.dumps(config(), indent=2) + "\n", encoding="utf-8")
    print(f"Index of {len(entries)} previews written to {dest}")


def main():
    parser = argparse.ArgumentParser()
    commands = parser.add_subparsers(dest="command", required=True)
    command = commands.add_parser("build")
    command.add_argument("--environments", required=True)
    command.add_argument("--dest", required=True)
    build(parser.parse_args())


if __name__ == "__main__":
    main()
