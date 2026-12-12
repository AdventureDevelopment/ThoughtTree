# Component library evaluation (D-30), 2026-12-12

## TL;DR

**Owner's decision, 2026-12-12: option A of the card, own components; no library (D-30 in `docs/ux-concept.md`).** Under ThoughtTree's own Content Security Policy, MudBlazor 9.15.0 breaks: its theme provider's `<style>` elements and its inline styles are blocked. Its tree has no `tree` or `treeitem` roles and no arrow-key navigation. Fluent UI Blazor 5.1.0 adds the smallest download of the three, and its tree passes axe and the arrow keys. Its providers write inline `style` attributes that the policy blocks, and its tree items sit in shadow DOM. Radzen.Blazor 13.7.0 renders its tree without a policy violation and moves with the arrow keys. It has one critical axe finding and a 16×24 toggle, and it loads a 1 MB icon font by default. It also depends on Microsoft.Extensions.AI, which ADR-071 rules out. None of the three trees carries the outliner's editing in the row (D-2, D-3, D-11, D-14, D-94), or indent, outdent and move. Each would be a view under ThoughtTree's own state model at most. Own components meet the criteria that were checked, and the outliner already runs on them.

## How the evaluation ran

- Scope: as the owner directed (2026-12-12), an evaluation against the criteria of `docs/ux-concept.md` section "Component library" (D-30, D-31, D-61), not the spike. No code in `src/` changed.
- Versions: the latest on nuget.org on 2026-12-12, each with a `net11.0` target: MudBlazor 9.15.0, Microsoft.FluentUI.AspNetCore.Components 5.1.0, Radzen.Blazor 13.7.0. Licence and dependencies come from each package's `.nuspec`.
- Probe: four throwaway Blazor WebAssembly apps on SDK 11.0.100 in a scratch folder outside the repository (not committed). The four were: an empty baseline with a minimal `ul role=tree`, and one per library that renders its tree component with three top items and three children.
- Each app was published in Release (trimmed, interpreted, Brotli). It was served with the exact policy of `src/ThoughtTree.Client/wwwroot/staticwebapp.config.json` as an HTTP header, with the import map hash computed. It was then opened in headless Chromium (Playwright) at 390×800.
- Recorded: policy violations from the console; the bytes transferred; axe-core 4.10.3 (WCAG 2.0 to 2.2 A/AA plus best practice, run in a second context with the policy bypassed so axe can be injected); a keyboard path (Tab, ArrowDown ×2, ArrowUp, ArrowLeft, ArrowRight, Home, End); the size of rows and toggles; and whether a child's indent mirrors under `dir=rtl`.
- axe findings `landmark-one-main`, `page-has-heading-one` and `region` came from the probe page (no `main`, no `h1`) and appeared in all four apps. They are left out below.
- Static check of each package's JavaScript for `eval`, `new Function`, `<style>` creation and `style` attribute writes.
- Documentation and issue trackers: listed under "Sources", all read on 2026-12-12. The MudBlazor and Fluent UI documentation sites are client-rendered and returned no readable content, so the facts for those two come from the packages and the probe.
- Not measured: AOT. The `wasm-tools` workload is not installed here, and PF5's 4.8 MB counts the AOT build. The sizes below are interpreted-build additions. Spike 1 measured AOT at about twice the interpreted transfer (spike 1 report, section "answers", Q2 download).

### Measured download (interpreted, trimmed, Brotli, one tree page)

| App | Transfer | Added to the baseline | Largest library file |
| --- | --- | --- | --- |
| Baseline | 2,447 KB | – | – |
| MudBlazor | 2,893 KB | +446 KB | `MudBlazor.wasm` 136 KB, CSS and JS 59 KB |
| Fluent UI | 2,778 KB | +331 KB | JS and CSS 101 KB |
| Radzen | 3,947 KB | +1,500 KB | `MaterialSymbolsOutlined.woff2` 1,044 KB |

PF5 is 4.8 MB Brotli, set as spike 1's AOT transfer of 4.38 MB plus about 10 % (architecture.md, PF5). That leaves about 0.4 MB for everything ThoughtTree adds beyond the spike app. The current client has not been measured against PF5 yet: the push gate's size budget starts with the first published client (`push-gate.yml`).

## Verdicts per candidate

### MudBlazor 9.15.0

| Criterion | Verdict | Evidence |
| --- | --- | --- |
| Strict CSP (ADR-045) | fails | 14 violations: `MudThemeProvider` renders 3 `<style>` elements (scrollbar, chart, theme variables), and items carry `style` attributes. Issue #4529, "Support strict CSP by removing inline styles and scripts", has been open since 2022 |
| Accessibility (ADR-033) | fails (tree) | The tree renders `ul`/`li` without `role=tree`/`treeitem`. Only the expand buttons take focus, and the arrow keys move nothing. axe raised no finding, because without roles it has no tree to check |
| Direction-neutral | unknown | Without items in the tree role the probe could not measure the mirroring |
| Download (PF5) | partly | +446 KB interpreted, more under AOT. That is more than the headroom of about 0.4 MB |
| Tokens, light and dark, calm look (D-31) | partly | The theme is a C# `MudTheme` written as `--mud-palette-*` variables into a `<style>` element that the policy blocks. The variables could be set from our own stylesheet instead (not tried). The look is Material |
| Touch targets 24×24 | meets | Expand button 32×32 |
| Licence (ADR-050) | meets | MIT. Dependencies: Microsoft.AspNetCore.Components(.Web), Microsoft.Extensions.Localization |

### Fluent UI Blazor 5.1.0

| Criterion | Verdict | Evidence |
| --- | --- | --- |
| Strict CSP (ADR-045) | partly | The tree renders. `FluentProviders` writes `style` attributes (`display: contents`, `z-index`) and the policy blocks 4 of them. The package's JavaScript creates `<style>` elements in 4 places and uses `adoptedStyleSheets`, which `style-src 'self'` does not block. No `eval` |
| Accessibility (ADR-033) | meets (probe) | No axe finding. The keyboard path ran Ideas, Draft, Second, Draft, Ideas, Draft, Ideas, Plans (arrows, Home, End). Screen readers were not tested |
| Direction-neutral | meets (probe) | Under `rtl` the child's indent mirrors |
| Download (PF5) | partly | +331 KB interpreted, the smallest of the three, but near the headroom |
| Tokens, light and dark, calm look (D-31) | unknown | v5 is built on Fluent UI web components (`fluent-tree`, shadow DOM). Restyling beyond the design tokens goes through `::part`. Whether Paper (D-33) can be reached was not tried |
| Touch targets 24×24 | partly | Chevron 24×24, at the minimum. Row height `size=small` |
| Licence (ADR-050) | meets | MIT. Dependencies: Microsoft.AspNetCore.Components.Web, Microsoft.Extensions.Http |

### Radzen.Blazor 13.7.0

| Criterion | Verdict | Evidence |
| --- | --- | --- |
| Strict CSP (ADR-045) | partly | The tree page showed 0 violations. Issues #526 and #1344 (both closed) and a 2021 forum thread report inline `style` attributes and inline handlers in other components. The package's JavaScript writes `style` 3 times and `innerHTML` 81 times |
| Accessibility (ADR-033) | partly | One critical axe finding, `aria-required-children`, on the tree. The keyboard path worked like Fluent's |
| Direction-neutral | meets (probe) | Under `rtl` the child's indent mirrors |
| Download (PF5) | fails as shipped | +1,500 KB. 1,044 KB of it is the Material Symbols icon font that the base theme loads. Without the font about +450 KB, not tried |
| Tokens, light and dark, calm look (D-31) | partly | Themes are static CSS files with `--rz-*` variables (nuget.org: "Full CSS variable customization"), so our tokens could map onto them (not tried). The themes on offer are Material, Fluent-like and Standard |
| Touch targets 24×24 | fails as shipped | Toggle 16×24, rows 24 to 26 high |
| Licence (ADR-050) | partly | MIT, but on `net11.0` it depends on Microsoft.Extensions.AI 10.11.1 for its AI components (nuget.org description). ADR-071 bans adding an AI SDK. Its references to Microsoft.AspNetCore.Components 11.0.1 lie above the 11.0.0 runtime of SDK 11.0.100 |

### Own components

| Criterion | Verdict | Evidence |
| --- | --- | --- |
| Strict CSP (ADR-045) | meets | Serves under the policy, with the `SecurityHeaderRules` checks |
| Accessibility (ADR-033) | meets for what exists | `role=tree`/`treeitem`, `aria-level`, `aria-expanded`, roving `tabindex` and a status region in `OutlinePage.razor` and `OutlineLine.razor`. Covered by the UI specs and component rules. Every future part has to be built and checked the same way |
| Direction-neutral | meets | The ADR-033 `verify` grep finds no `left`/`right` |
| Download (PF5) | meets | Nothing added beyond our own code |
| Tokens, calm look (D-31) | meets | `tokens.css` and `app.css`, ADR-064 |
| Touch targets 24×24 | meets | ADR-033 rule, checked by specs |
| Licence (ADR-050) | meets | No new dependency |
| Cost | – | Every further part (menus, sheets, pickers D-9, drag D-88/D-89, the note editor D-61) is built, made accessible and tested by us |

## The tree components and the outliner

What the outliner does today (`OutlineLine.razor`, `OutlinePage.razor`, D1 of `docs/design/2026-12-12-d1-screen-state.md`): each row switches between showing the title and a `textarea` in place. Keys go to `OutlineScreen`, whose `ScreenState` decides what each key does (indent, outdent, move, Enter, Backspace, Escape). Selection, editing, capture and Focus are cases of that one state. Focus moves through `KeyboardFocus`. The capture message is a status region.

| Outliner need | MudTreeView | FluentTreeView | RadzenTree |
| --- | --- | --- | --- |
| Title edited in the row (D-2, D-3, D-11, D-14, D-94) | unknown: `ItemTemplate` and `Content` can hold a field, but the library's click handling around it was not tried | unknown: `ItemTemplate`, but the tree's `focusgroup` takes the arrow keys and Home and End, which a field in the row also needs | unknown: `Template`, same question about the tree's key handling |
| Indent, outdent, move by keyboard | fails: not offered (our state could do it and re-render) | fails: not offered | fails: not offered |
| Collapse | meets: `Expanded` per item | meets | meets |
| Focus and caret control | fails: items do not take focus | partly: focus sits in shadow DOM, out of reach of `KeyboardFocus` and the test ids | partly: arrows move focus; caret in a field not tried |
| Live-region announcements | fails: none of its own; ours would stay | fails: none for tree changes | fails: none for tree changes |
| Drag (D-6, D-88, D-89) | unknown: none in the tree API | partly: a separate `FluentDragContainer`, not the tree's | partly: drag and drop is in the documentation; the hold-to-lift of D-88 and the zones of D-89 are not |
| Large trees, 10,000 items (PF1, PF2) | partly: `Virtualize` with a flattened projection, not measured | unknown: `LazyLoadItems` only | unknown: no virtualisation in the API |
| Our state owns selection and editing (ADR-041) | partly: `SelectedValue`/`SelectedValues` can be bound, but the tree also keeps them itself | partly: `SelectedId`/`SelectedItem` can be bound | partly: `Value` can be bound |
| Base for the outliner | no | at most a view, with the shadow DOM limits above | at most a view, after the axe finding is fixed |

What a switch would cost, given D1: `OutlineScreen` keeps its public members, so the application layer and the 29 Client.App spec classes stay. What changes is the UI layer. That is `OutlineLine.razor` with `.razor.cs` (66 and 177 lines), `OutlinePage.razor` with `.razor.cs` (81 and 115), `KeyboardFocus`, and the parts of `app.css` (757 lines) that style the outline. It also covers the UI spec helpers that find rows by test id and role (shadow DOM for Fluent), and the component rules, whose `ComponentRules` checks would then also see library markup. Each library brings its own key handling, which would have to be switched off or worked around where it conflicts with the keys of D1's `LineState`. Each library's theming would also have to be wired to `tokens.css`.

## What stays unknown and only a spike could settle

- Whether a field in the row of Fluent's and Radzen's tree keeps the caret and all keys (Enter, leading space, Backspace, Tab, Shift+Tab, Escape, `##`, `@@`) without the tree taking them.
- Size under AOT for each library, and Radzen without the icon font, against PF5 measured on the real client.
- Whether Paper (D-33) can be reached through each library's variables without inline styles: MudBlazor's palette from our own stylesheet, Fluent's tokens and `::part`, Radzen's `--rz-*`.
- Whether Fluent's provider styles can be left out, so it runs without violations.
- Screen readers (VoiceOver, TalkBack, NVDA) on each tree, beyond axe.
- 10,000 items in MudTreeView's `Virtualize` and in the two trees without virtualisation (PF1, PF2).
- The note editor of D-61. None of the three libraries offers a Markdown editor that formats as you type, so the note stays our own or another dependency whichever option is chosen. Not evaluated further.

## Card for the owner: D-30

**Owner's decision, 2026-12-12: option A, confirm own components.**

The evidence above leaves these options. None of the three trees carries the outliner's editing.

| Option | What follows | Risks |
| --- | --- | --- |
| A. Confirm own components | D-30 is closed without a library. The queue items blocked by D-30 continue on the current components. Nothing is added to PF5, and the policy stays as it is | Every further part is our own work and needs its own accessibility checks: menus, sheets, picker D-9, drag D-88/D-89, note editor D-61 |
| B. Own outliner, Fluent UI Blazor for other parts | The outline stays our own. Fluent supplies menus, dialogs and similar parts. That needs one spike: provider styles under the policy, Paper through its tokens, AOT size | Inline styles from the providers; shadow DOM against test ids and `KeyboardFocus`; Fluent's look shows through; about 0.33 MB or more of PF5 |
| C. Own outliner, Radzen for other parts | Like B with Radzen. The spike also has to drop the icon font and fix the 16×24 targets | Microsoft.Extensions.AI comes along as a dependency (ADR-071), so an owner decision on the ADR is needed first; inline styles in other components (issues #526, #1344); 1.5 MB as shipped |
| D. Run the D-30 spike first | The questions under "unknown" are measured on the real client (field in the row, AOT size, Paper, screen readers) before A, B or C | Own UI work stays paused until the spike ends, including the 8 queue items that D-30 blocks |

MudBlazor appears in no option because it fails the policy with its theme provider (#4529, open) and its tree has no tree roles. Taking it up would need ADR-045 changed.

## Sources (all read 2026-12-12)

- Packages and `.nuspec` files: https://api.nuget.org/v3-flatcontainer/mudblazor/9.15.0/mudblazor.9.15.0.nupkg, https://api.nuget.org/v3-flatcontainer/microsoft.fluentui.aspnetcore.components/5.1.0/microsoft.fluentui.aspnetcore.components.5.1.0.nupkg, https://api.nuget.org/v3-flatcontainer/radzen.blazor/13.7.0/radzen.blazor.13.7.0.nupkg
- Radzen.Blazor on nuget.org, description and the Microsoft.Extensions.AI dependency: https://www.nuget.org/packages/Radzen.Blazor
- MudBlazor issue tracker, CSP: https://github.com/MudBlazor/MudBlazor/issues?q=is%3Aissue+CSP (#4529); tree and keyboard: https://github.com/MudBlazor/MudBlazor/issues?q=is%3Aissue+treeview+keyboard (no results)
- MudBlazor TreeView documentation: https://mudblazor.com/components/treeview (client-rendered, no readable content)
- Fluent UI Blazor issue tracker, CSP: https://github.com/microsoft/fluentui-blazor/issues?q=is%3Aissue+CSP (#2783, #1684)
- Fluent UI Blazor documentation: https://www.fluentui-blazor.net/ (client-rendered, no readable content)
- Radzen tree and accessibility: https://blazor.radzen.com/tree, https://blazor.radzen.com/accessibility
- Radzen issue tracker, CSP: https://github.com/radzenhq/radzen-blazor/issues?q=is%3Aissue+CSP (#526, #1344); forum: https://forum.radzen.com/t/content-security-policy/6614
- Blazor and CSP: https://learn.microsoft.com/en-us/aspnet/core/blazor/security/content-security-policy
