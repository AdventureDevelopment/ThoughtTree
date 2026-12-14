# Note editor evaluation (D-61), 2026-12-14

## TL;DR

Later on 2026-12-14: the owner chose CodeMirror 6 (decision 1 of `docs/design/2026-12-14-markdown.md`), and `2026-12-14-codemirror-csp-firefox.md` replaced the shadow-root route below with a static style sheet built with the bundle and mounted in the page; the shadow-root statements in this report record what was measured first.

The evaluation of D-30 left the note editor of D-61 open (`2026-12-12-component-library-evaluation.md`, section "What stays unknown"). It compares five editors against the criteria of "Component library" in `docs/ux-concept.md`. CodeMirror 6 is the only one that edits the Markdown text itself and can show the markers faintly on the cursor's line only. That is D-61 as written, and it took about ten lines in the probe. It adds the least JavaScript of the libraries (table 1), and it runs under ThoughtTree's style policy once it is mounted in an open shadow root (table 2). ProseMirror, TipTap, Milkdown and Lexical edit a document model and write Markdown back through a serializer. That serializer rewrote text the user did not touch (`- ` became `* ` with ProseMirror), and none of them shows markers. An own editor over a `textarea` adds no JavaScript and keeps the browser's own touch, input method and screen reader behaviour. It cannot format as you type, so D-61 would not be met. The design note `docs/design/2026-12-14-markdown.md` takes CodeMirror 6 for writing and its own C# parser for reading and titles. Its card 1 puts the choice to the owner.

## How the evaluation ran

- Scope: as the coordinator directed (owner's plan, 2026-12-14), an evaluation in a scratch folder outside the repository (not committed); no code in `src/` changed.
- Versions: the latest on npm on 2026-12-14: `@codemirror/view` 6.44.3, `@codemirror/state` 6.7.6, `@lezer/markdown` 1.8.3; `prosemirror-view` 1.44.3, `prosemirror-markdown` 1.14.1; `@tiptap/core`, `@tiptap/starter-kit` and `@tiptap/markdown` 3.35.2; `lexical` and `@lexical/*` 0.54.0; `@milkdown/kit` 7.25.0. For the reading view: Markdig 0.44.0 (NuGet).
- Each editor was bundled in a realistic minimal setup: Markdown parsing and writing, history, keymap, lists, and for ProseMirror input rules. CodeMirror also had the GFM parser and a plugin that hides markers off the cursor's line. The bundles were built with esbuild 0.28.2 (`--bundle --minify`) and compressed with gzip 9 and Brotli 11.
- Probe: each bundle on a page served with the style and script directives of `staticwebapp.config.json` (`style-src 'self'`, `script-src 'self'`) as an HTTP header. It was opened in headless Chromium (Playwright), the probe typed ` more **x**` at the end, then read back the Markdown, the policy violations, `<style>` elements and `style` attributes.
- Licences come from each package's `package.json` over the whole installed tree (`license-checker`).
- Not measured: Firefox for Android, Safari, and screen readers (VoiceOver, TalkBack, NVDA). This container has only Chromium. The statements on those below come from the projects' documentation and issue trackers as known to the worker; they were not re-read in this session, and table 3 marks them "not tested".

## Table 1: download added (JavaScript, minified)

| Editor | Minified | gzip | Brotli |
| --- | --- | --- | --- |
| CodeMirror 6 with `@lezer/markdown` (GFM), history, keymap, marker plugin | 306 KB | 99 KB | 86 KB |
| ProseMirror with `prosemirror-markdown` (brings markdown-it), commands, history, input rules, lists | 324 KB | 111 KB | 97 KB |
| Milkdown (ProseMirror and remark), CommonMark preset, history | 396 KB | 122 KB | 106 KB |
| TipTap (ProseMirror) with starter kit and `@tiptap/markdown` (brings marked) | 450 KB | 142 KB | 122 KB |
| Lexical with rich text, lists, links, code, history, Markdown shortcuts | 471 KB | 156 KB | 130 KB |
| Own editor over `textarea` | 0 | 0 | 0 |

The JavaScript does not change with AOT, unlike the .NET parts. `@codemirror/lang-markdown` itself brings in the HTML, CSS and JavaScript languages for embedded code, which makes 497 KB minified (171 KB gzip). The row above builds the Markdown language from `@lezer/markdown` directly. For the reading view, Markdig 0.44.0 (BSD-2-Clause) is 469 KB as IL, 146 KB Brotli before trimming. Under AOT it is larger: spike 1 measured AOT at about twice the interpreted transfer (spike 1 report, section "answers", Q2). An own C# parser for the subset of table 3 is estimated at 20 to 40 KB Brotli; that number is an estimate, not a measurement. PF5 leaves about 0.4 MB for what ThoughtTree adds beyond the spike app (component library evaluation, "Measured download").

## Table 2: probe under the policy (Chromium)

| Editor | Policy violations | Markdown after typing ` more **x**` | Text the user did not touch |
| --- | --- | --- | --- |
| CodeMirror 6, mounted in the page | 1 (`style-src-elem`: style-mod's `<style>` element; the editor's base theme is lost) | as typed | unchanged |
| CodeMirror 6, mounted in an open shadow root | 0 (styles go through `adoptedStyleSheets`) | as typed | unchanged |
| ProseMirror | 0 | `**x**` escaped to `\*\*x\*\*` (no input rule for bold in the setup) | `- one` rewritten to `* one` |
| TipTap, default | 1 (`<style>` element) | typed text landed in a new paragraph | unchanged |
| TipTap, `injectCSS: false` | 0 | as default | unchanged |
| Milkdown | 0 | as typed, a trailing newline added | unchanged |
| Lexical | 0 | typed text not taken (focus not reached by a click in the probe; not pursued) | unchanged |

CodeMirror's marker plugin: with the cursor at the end, the first line read `Hello bold and it`; with the cursor on it, `Hello **bold** and *it*`.

## Table 2b: ADR-045, the strict Content Security Policy

ADR-045 allows no `unsafe-inline` styles or scripts and no `unsafe-eval` (only Blazor's `wasm-unsafe-eval`). It also allows nothing loaded from third parties and no remote pictures from Markdown (with ADR-052: a placeholder with the address). How it was checked: (1) Probe pages served with `default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'` as HTTP header, counting `securitypolicyviolation` events, with a note that contains `![pic](https://example.com/a.png)`. (2) A search of each minified bundle for `eval(`, `new Function` and `setAttribute("style"` (none found in any bundle) and for addresses (only comment or error-message URLs: `w3.org`, `github.com`, `prosemirror.net`, `lexical.dev`, none fetched). (3) The `<style>` elements and `adoptedStyleSheets` after mounting. `style` properties set through the CSSOM (`element.style.x = …`) are not blocked by `style-src` and were not counted as violations. The same holds for `adoptedStyleSheets`: current browsers do not apply `style-src` to constructed style sheets, so CodeMirror's 0 violations rest on a gap in the policy, not on something the policy allows; a browser that closes the gap would block the editor's styles. Only Chromium was probed. `EditorView.cspNonce` is no way out: a nonce needs a fresh value per response, which static hosting (ADR-045, Azure Static Web Apps) cannot give. The design note plans a UI spec that fails on any violation, in three browsers once the push gate has them.

| Editor | Inline styles | Scripts, eval | Third parties | Remote picture in the note | Verdict |
| --- | --- | --- | --- | --- | --- |
| CodeMirror 6 in an open shadow root | none: styles through `adoptedStyleSheets` (probe); mounted in the page instead, style-mod adds a `<style>` element that the policy blocks | no `eval` or `new Function` | none loaded | not loaded: the picture is its Markdown text; the placeholder with its address that ADR-052 asks for is our own widget, off the cursor's line | works under the policy, in a shadow root, through the `adoptedStyleSheets` gap (Chromium only) |
| ProseMirror with `prosemirror-markdown` | none | none | none | the default schema renders `<img src>`: the probe tried to load it and the policy blocked it (1 `img-src` violation) | works only with the image node replaced by a placeholder node (our own code) |
| TipTap, `injectCSS: false` | none; with the default `injectCSS` a `<style>` element is blocked | none | none | starter kit has no image node: the picture is dropped and saved as `pic`, its address lost | works under the policy; loses the picture's Markdown (ADR-029) unless an image node with a placeholder is added |
| Milkdown | none | none | none | the CommonMark preset renders `<img src>`: blocked by the policy (1 violation) | works only with its image node replaced |
| Lexical | none | none | none | kept as text, nothing loaded | works under the policy |
| Own `textarea` | none | none | none | text | works under the policy |

## Table 3: criteria of "Component library" and D-61

| Criterion | CodeMirror 6 | ProseMirror or TipTap | Milkdown | Lexical | Own `textarea` |
| --- | --- | --- | --- | --- | --- |
| Formats as you type, markers faint on the cursor's line (D-61) | meets (probe) | partly: formats, never shows markers | partly: as ProseMirror | partly: formats, no markers | fails: plain text; an overlay can colour markers but not change sizes |
| Markdown is the stored text (ADR-029) | meets: the document is the Markdown text | partly: model serialized back; rewrites untouched text, drops syntax its schema lacks | partly: remark round trip | partly: transformers round trip | meets |
| Strict CSP (ADR-045, table 2b) | meets in a shadow root (probe) | partly: ProseMirror needs its image node replaced; TipTap needs `injectCSS: false` and drops pictures | partly: image node replaced | meets (probe) | meets |
| Touch, Firefox for Android | not tested; documented mobile and Android input method support, an active issue tracker | not tested; long-standing Android input method issues reported | as ProseMirror | not tested; many Android input method issues in its tracker | meets: the browser's own field |
| Screen reader | not tested; `role=textbox` and `aria-multiline` (probe); reads the markers on the cursor's line | not tested; semantic HTML (lists, `strong`) inside the editable area | as ProseMirror | not tested; semantic HTML | meets: native field; reads all markers |
| Keyboard paths | meets: own keymap (Ctrl+B, Ctrl+I, Ctrl+K, undo) | meets | meets | meets | partly: keys through our handlers |
| Pasted HTML to Markdown (D-61, D-62, step 4) | own converter needed; the design note puts it in C# (ADR-042) | built in through the schema, then our ADR-052 rules | built in | built in | own converter needed |
| Tables, `[[` links | tables in the GFM parser; their look while writing is our own; `[[` our own picker | extensions; serialization ours | plugins | nodes ours | text only |
| Writing directions (ADR-033) | per-line direction (`EditorView.perLineTextDirection`) | `dir` on the editable area | as ProseMirror | built in | `dir=auto` |
| Download (table 1) | 86 KB | 97 to 122 KB | 106 KB | 130 KB | 0 |
| Licence (ADR-050) | MIT, whole tree; first npm code shipped to users, and ADR-050's general licence check is not implemented (`checks.yml`), so a locked build and a rule like `DeployToolRules` are needed for any library option | MIT; `prosemirror-markdown` brings markdown-it, which depends on `argparse` (PSF-2.0, not on the approved list); TipTap's markdown uses marked (MIT) | MIT; `dompurify` (MPL-2.0 or Apache-2.0) | MIT | none added |
| Blazor interop in the adapters (ADR-042) | one JS module, callbacks through `[JSInvokable]` in `ThoughtTree.Client.Adapters` | same | same | same | Blazor's own bindings, as today |
| Cost of our own code | marker plugin, toolbar commands, table look, paste converter, build of the bundle | Markdown schema and serializer settings, toolbar, paste rules | presets, toolbar | transformers, toolbar | renderer only; as-you-type dropped |

## What stays unknown

- Firefox for Android and Safari on iOS with each editor's input method handling: a go/no-go check on the owner's Android phone and tablet as step 1, before the editor is built (decision 1 of the design note), and on the device queue for iOS.
- Screen readers on CodeMirror's hidden markers, and whether bold or a list is announced.
- Whether the shadow root keeps `KeyboardFocus` and the UI spec helpers simple. Playwright's locators pierce open shadow roots; the focus goes through the adapter.

## Sources

Read 2026-12-14: the npm packages and their `package.json` (https://registry.npmjs.org/, the versions above) and the Markdig package below. The documentation links name where the behaviour used above is documented; they were not fetched in this session.

- CodeMirror: style injection and `EditorView.cspNonce`, https://codemirror.net/docs/ref/#view.EditorView^cspNonce; mobile support, https://codemirror.net/docs/guide/; per-line direction, https://codemirror.net/docs/ref/#view.EditorView^perLineTextDirection
- style-mod (adopted style sheets inside a shadow root): https://github.com/marijnh/style-mod
- ProseMirror Markdown: https://github.com/ProseMirror/prosemirror-markdown
- TipTap `injectCSS`: https://tiptap.dev/docs/editor/api/editor#injectcss
- Markdig 0.44.0: https://api.nuget.org/v3-flatcontainer/markdig/0.44.0/markdig.0.44.0.nupkg
