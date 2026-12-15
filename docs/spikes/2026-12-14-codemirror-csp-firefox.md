# CodeMirror 6 under the strict policy in Firefox (ADR-045), 2026-12-14

## TL;DR

Firefox 155 behaves like Chromium 158: style-mod puts CodeMirror's styles into a constructed sheet in an open shadow root, the browser applies it, and no `securitypolicyviolation` fires; mounted in the page, style-mod's `<style>` element is blocked and the editor loses its base theme (table 1). The gap gives an attacker no way out: a constructed sheet with `url()` to a third party is still blocked by `img-src` and `font-src`, `@import` is dropped, the third-party server saw 0 requests, and only script that already runs from `'self'` can build such a sheet (table 2). The gap can be closed: CodeMirror's styles built at build time into a static 7 KB sheet served from `'self'`, with style-mod's run-time mount replaced, give the same computed styles on all 58 editor elements, byte-identical screenshots and 0 violations, in the page or in a shadow root, in both browsers (table 3). The shadow root is then not needed. Five checks were prototyped that hold the rules whatever a browser enforces (table 4). WebKit could not run in this container.

## How the spike ran

- Code: `spikes/codemirror-csp/` (README there). Versions: `@codemirror/view` 6.44.3, `@codemirror/state` 6.7.6, `@codemirror/language` 6.13.1, `@codemirror/commands` 6.11.2, `@codemirror/lang-markdown` 6.5.3, `@lezer/markdown` 1.8.3, style-mod 4.1.5, esbuild 0.28.2. The editor has GFM Markdown, history, keymap, `drawSelection`, the default highlight style, a theme with CSS variables and the marker plugin of the evaluation.
- Policy: the `Content-Security-Policy` of `src/ThoughtTree.Client/wwwroot/staticwebapp.config.json`, read from the file, sent as an HTTP header (`style-src 'self'`, no `'unsafe-inline'`); only the import map hash was removed, since the probe pages have no import map.
- Browsers: Playwright 1.63 with Chromium 158.0.8127.88 (preinstalled) and Firefox 155.0 (downloaded by `playwright install firefox` into the session scratch folder; nothing installed system-wide). WebKit was downloaded but does not start: 12 system libraries are missing (GTK 4, GStreamer and others), and the container's package lists are empty; installing them would change the environment, so WebKit was not run.
- Each variant: page served by a local server on `localhost:8090`, a second server on `127.0.0.1:8091` as the third party that logs every request; the probe types ` more **x**` at the end, reads the Markdown, the violations (a listener installed before any other script), `<style>` elements, adopted sheets, 23 computed properties of every element of the editor, and a screenshot. Results: `spikes/codemirror-csp/results/report.json`.

## Table 1: does the gap hold in Firefox? (question 1)

| Variant | Browser | Violations | Styles found | Base theme applied | Markdown after typing | Marker plugin off the cursor's line |
| --- | --- | --- | --- | --- | --- | --- |
| style-mod as published, mounted in the page | Chromium 158 | 1 (`style-src-elem`, the `<style>` element) | 1 `<style>` element, 0 rules | no: all 58 elements differ from the shadow-root variant | as typed | `Hello bold and it` |
| style-mod as published, mounted in the page | Firefox 155 | 1 (`style-src-elem`) | 1 `<style>` element, 0 rules | no: all 58 elements differ | as typed | `Hello bold and it` |
| style-mod as published, open shadow root | Chromium 158 | 0 | 1 adopted sheet in the shadow root, 102 rules | yes | as typed | `Hello bold and it` |
| style-mod as published, open shadow root | Firefox 155 | 0 | 1 adopted sheet in the shadow root, 102 rules | yes | as typed | `Hello bold and it` |

style-mod 4.1.5 decides by the root: a shadow root (no `head`, `adoptedStyleSheets` present) gets a `new CSSStyleSheet` filled with `insertRule`; a document gets a `<style>` element whose `textContent` is set (`StyleSet` in `style-mod/src/style-mod.js`). Neither browser applies `style-src` to constructed sheets. That `style-src` does not govern the CSSOM is how the CSP specification is written (documented, not re-read in this session); whether a browser will ever apply it to constructed sheets stays unknown.

## Table 2: what the gap gives an attacker (question 2)

Attack page served with the same policy; a script from `'self'` (`src/attack.js`) tries each way, and the third-party server counts what reaches it.

| Attempt | Chromium 158 | Firefox 155 |
| --- | --- | --- |
| Constructed sheet, harmless rule (`color`) | applied, 0 violations | applied, 0 violations |
| Constructed sheet, `background-image: url(third party)` | sheet applied, image blocked (`img-src`) | same |
| Constructed sheet, `@font-face src: url(third party)` used by an element | font blocked (`font-src`) | same (reported twice) |
| Constructed sheet, `@import url(third party)` with `replaceSync` and with `replace` | `@import` dropped (1 rule of 2 kept), no request, no violation | same |
| `insertRule` with `url()` into our own `<link>` sheet | image blocked (`img-src`) | same |
| `element.style.backgroundImage` and `style.cssText` with `url()` (CSSOM) | applied, image blocked (`img-src`) | same |
| `<style>` element created by script, and one in the page markup | blocked (`style-src-elem`) | same |
| `setAttribute("style", …)` and `style` attributes in injected markup | blocked (`style-src-attr`; Chromium reports one more on the document) | blocked (`style-src-attr`) |
| `<link rel=stylesheet>` to the third party, injected | blocked (`style-src-elem`) | same |
| Inline `<script>` that builds a constructed sheet | blocked (`script-src-elem`), did not run | same |
| `onerror` handler in injected markup that builds a sheet | blocked (`script-src-attr`), did not run | same |
| Requests that reached the third-party server | 0 | 0 |

So styles cannot send data out: every `url()` in a sheet, however it was made, is held by `img-src`, `font-src` or `style-src`. To make a constructed sheet at all, code must already run from `'self'` (`script-src`); markup in a note cannot. Code that runs from `'self'` can already change the page in any way, so the gap adds nothing to it except restyling without a violation report, which is what the checks of table 4 catch.

## Table 3: closing the gap with a static sheet (question 3)

How: the bundle resolves `style-mod` to a shim made at build time from the installed style-mod by two text replacements: `mount()` only records the modules it is given, and `StyleSet` (the code that writes `<style>` or adopted sheets) is removed. A build step loads that bundle once in headless Chromium without a policy and writes the recorded rules, in mount order, to `codemirror.css`, which the page links from `'self'` (in a shadow root, a `<link>` inside it). Class names (`ͼ1`, `ͼ2`, …) come from a counter in the order modules are created, so the sheet fits exactly the bundle it was made from.

| Check | Chromium 158 | Firefox 155 |
| --- | --- | --- |
| Static sheet against the sheet style-mod adopts at run time | 102 rules each, same rules in the same order (compared after the browser parsed both) | not run; the sheet is the same file |
| Violations, static sheet, mounted in the page | 0 | 0 |
| Violations, static sheet, open shadow root | 0 | 0 |
| `<style>` elements and adopted sheets | 0 and 0 | 0 and 0 |
| 23 computed properties of all 58 elements, against style-mod in a shadow root | identical | identical |
| Screenshot against style-mod in a shadow root | byte-identical PNG | byte-identical PNG |
| Markdown after typing, marker plugin | as typed, `Hello bold and it` | same |
| A theme added after mount (`appendConfig`) | not in the sheet: its rule is missing and applies nowhere, 0 violations; the recorded-module check of table 4 names it | same |

| Size | Minified | gzip | Brotli |
| --- | --- | --- | --- |
| `codemirror.css` | 7,012 B | 2,160 B | 1,791 B |
| Bundle with style-mod as published | 516,545 B | 179,206 B | 151,887 B |
| Bundle with the static shim | 515,476 B | 178,884 B | 151,531 B |

The bundle here includes `@codemirror/lang-markdown`'s embedded languages, so it is larger than the evaluation's 86 KB Brotli (evaluation table 1); only the difference between the two rows matters.

Cost of keeping in step, measured where marked, otherwise estimated:

- style-mod: the shim follows the installed version; the build fails when either replacement does not match exactly once. style-mod published 4.1.3 (2025-10-17), 4.1.4 (2026-09-18) and 4.1.5 (2026-11-17) (npm registry).
- CodeMirror: the sheet must be rebuilt with every bundle; `@codemirror/view` published 12 versions from 2026-08-04 to 2026-12-10 (npm registry). In the app, the sheet would be committed beside the bundle and the branch check would rebuild both and fail on any byte of difference, as the design note already plans for the bundle; the build step needs headless Chromium (the branch check has it for the UI specs). Generating the sheet in Node without a browser was not tried.
- A CodeMirror feature that mounts styles later (a panel, tooltips, a theme switched at run time) is unstyled until it is part of the configuration the build step loads; the recorded-module check finds it.
- Own code in the spike: 39 lines for the shim and the bundles (`build.mjs`, which also builds the probe pages), 35 for the sheet and its comparison (`generate-css.mjs`), plus the page scripts of the checks.

## Table 4: checks that secure the rules whatever the browser enforces (question 4)

| Check | What it catches | Prototyped | Result in the probe |
| --- | --- | --- | --- |
| UI spec fails on any `securitypolicyviolation` (listener installed before the app's scripts) | `<style>` elements, `style` attributes, inline scripts, third-party loads | yes (`probe-common.js`) | 1 for style-mod in the page, 0 for every other variant, both browsers |
| UI spec audits the styles: walks the document and every shadow root, fails on any adopted sheet, any `<style>` element and any `<link>` sheet not on a list | the gap itself, which the violation spec cannot see | yes (`auditStyles`) | finds the 102-rule adopted sheet of style-mod in a shadow root; empty for the static sheet, both browsers |
| UI spec compares the modules the shim recorded with the static sheet | styles CodeMirror wants that the sheet lacks (a late theme, a new feature) | yes | 0 missing; 1 missing for the late theme, both browsers |
| Build check: the static sheet equals the rules style-mod adopts in a shadow root | a shim that renders differently from style-mod | yes (`generate-css.mjs`) | 102 = 102, same order |
| Rule over the shipped bundle: fails on `CSSStyleSheet`, `replaceSync`, `insertRule`, `adoptedStyleSheets`, `createElement("style")`, `setAttribute("style")` outside an approved file; reports `style.cssText`, `innerHTML`, `eval`, `new Function` | style injection APIs coming in with a library update | yes (`bundle-rule.mjs`) | style-mod bundle fails (2, 1, 4 and 1 hits); static bundle passes; both have 5 `style.cssText` (CodeMirror's own CSSOM positioning, not governed by `style-src`, its `url()` still held by `img-src`) and no `innerHTML`, `eval` or `new Function` |
| Trusted Types (`require-trusted-types-for 'script'`) | script sinks (`innerHTML`, `eval`, script URLs), not styles | measured, not proposed for the policy | `window.trustedTypes` exists in both browsers; CodeMirror ran with 0 Trusted Types violations in both; style-mod's `<style>` still reported only as `style-src-elem`. Blazor under Trusted Types was not tested, and adding it changes ADR-045's policy (owner) |

## Device check on the owner's devices (owner, 2026-12-14)

Step 1 of `docs/design/2026-12-14-markdown.md`: the spike build `spikes/note-editor-device/` (pull request #79, closed unmerged) on its preview, with this report's static sheet under the app's policy. Result: **go for CodeMirror 6** (decision 1).

| Device and browser | Result |
| --- | --- |
| Fairphone 5, Firefox and Chrome for Android | 0 policy violations in both; typing with autocorrect as the selected keyboard does it; markers faint only on the cursor's line; long-press selection handles and the copy menu work; the toolbar sits above the on-screen keyboard, ▶ opens the second row; ⇤ ⇥ on a list line, bold, undo and redo work |
| Fairphone 5, TalkBack | reads the button names and the note text; on the cursor's line it reads the markers (they are text being edited), on other lines not; it announces headings; it does not announce bold (as TalkBack does elsewhere) and does not say "list" in the editor (the lines are text), but reads the list lines; moving by characters and by lines works |
| Tablet, on-screen keyboard | one toolbar row above the keyboard; the toolbar spanned the full width while the note was a centred column, which looked small and odd. **Decided by the owner, 2026-12-14: on the tablet the toolbar is aligned with the note column and centred with it** |
| Tablet, hardware keyboard | not checked (no keyboard at hand); checked on the preview of step 2 instead |
| Desktop Chromium and Firefox | the keys of decision 4 passed in the spike's checks (`spikes/note-editor-device/check.mjs`) |


## What changes for the design note

- The editor needs no shadow root: with the static sheet it runs under the policy in the page. The open question of the evaluation ("whether the shadow root keeps `KeyboardFocus` and the UI spec helpers simple") falls away.
- The policy line and card 1 no longer rest on the gap; they name the static sheet, its build step and the style audit spec.

## What stays unknown

- WebKit and Safari: not run (missing system libraries in this container).
- Firefox for Android and Chrome for Android: checked on the owner's phone on 2026-12-14 (section "Device check on the owner's devices").
- Whether a browser will one day apply `style-src` to constructed sheets; with the static sheet it no longer matters.
- Blazor WebAssembly under Trusted Types.
- Which CodeMirror modules the full editor of step 2 mounts (search, tooltips, the table look of card 3); the build step must load that configuration.

## Sources

- npm registry, 2026-12-14: the versions above and the publish dates of style-mod and `@codemirror/view`.
- style-mod 4.1.5 source, `src/style-mod.js` (`StyleModule.mount`, `StyleSet`), read in this session.
- `@codemirror/view` 6.44.3, `dist/index.js` (`mountStyles`, `EditorView.cspNonce`), read in this session.
- CSP Level 3 on the CSSOM and Trusted Types on script sinks: documented, not re-read in this session.
