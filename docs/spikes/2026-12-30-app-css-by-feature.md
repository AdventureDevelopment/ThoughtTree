# Can `app.css` be split by feature? 2026-12-30

## TL;DR

Yes. Capture and Focus each bring their styles in their own folder, and the look, the tokens, the content security policy, offline use and the download size are kept (tables 1 and 2). Two ways work: plain `.css` files that the build joins into `app.css` (option 2), and Blazor's CSS isolation (option 1). Option 2 leaves the requests and nearly the size as they are, but the join is build code of our own. Option 1 is ready-made, but needs `::deep` in many rules and two extra elements, adds a request, turns one accepted spec red, and leaves three rules in `app.css` that name both features. In both, what features share stays in one shared file. **Checked in Chromium only; the app has no service worker yet, so offline ran with the one of the Blazor template.**

## What is there

- `app.css` has three kinds of rules: shared ones (page, bars, rows, menus, sheets, formatted text), ones of one feature, and groups that list classes of several features for one look, such as the focus ring.
- Capture is mostly on its own. Focus shares the top bar, the tools, the sheets and the formatted text, and has the most rules of all features. These two were tried.
- Order matters between shared and feature rules: `.branch` has to come after `.outline`, `.focus-top-bar` after `.top-bar`. With the features before the shared rules, 34 of the 66 pictures change (table 1). Between Capture and Focus, order does not matter.
- One feature reaches into the other: three rules move the capture button when Focus or its note toolbar shows.

## The options

| | Known solution | Tried | Result |
| --- | --- | --- | --- |
| 1 | Blazor CSS isolation: `.razor.css` next to the component; the SDK adds an attribute per component and bundles them ([docs](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-11.0)) | Built, commit ad19c36 | Works, with the consequences below |
| 2 | Plain `.css` files per feature, joined by the build | Built, commit f739af6 | Works, with the consequences below |
| 3 | Plain `.css` files, each with its own `<link>` or `@import` | Dropped, not built | Every feature adds a line to a shared file, which is what M4 is to avoid; each feature adds a request; compressed apart, the three parts are larger than joined (table 2) |

## How it ran

- Main is 65a85ce. Every option was published in Release with `eng/deploy/publish-client.sh`, without AOT, and served with the headers of `staticwebapp.config.json` and the Brotli files. SDK 11.0.101, headless Chromium of the session container. Scripts: `spikes/css-by-feature`.
- Looks: phone (Pixel 7) and tablet (Galaxy Tab S4, landscape), light and dark. Screens: outline, More menu, item menu, export sheet, capture sheet, capture sheet over Focus, Focus reading, writing the title, writing the note (keyboard on screen, no keyboard, neither; on the phone also the second toolbar row), paste sheet, back in the outline, and the focus rings of the capture button, Close and Back. The keyboard states were set by hand on the page, the ring of Close through the browser's tools.
- Besides the pixels, the computed styles of the first two elements of each kind were compared on every screen.
- Offline: load once, install the service worker, go offline, reload; then update to a version whose capture button is square, a change in the styles of one feature, and reload offline again.

## Table 1: the look, against main

| Compared with main | Pictures that differ, of 66 | Computed values that differ, in 10,702 computed styles |
| --- | --- | --- |
| Main a second time (the spread) | 0 | 1 (the blinking caret) |
| 1 isolation | 0 | 32 (the mouse pointer over captured lines) |
| 2 joined | 0 | 0 |
| 2 joined, Focus before Capture | 0 | 0 |
| 2 joined, features before the shared rules | 34 | 706 |

- The 32 values of option 1: `.captured { cursor: default }` has no effect on main, because a shared rule is stronger. The added attribute makes the feature's rule stronger, so it takes effect. A person sees it only with a mouse.

## Table 2: everything else

| | Main | 1 isolation | 2 joined |
| --- | --- | --- | --- |
| Styles as downloaded, Brotli, bytes | 7,172 | 8,122 | 7,202 |
| Style files requested | 3 | 4 | 3 |
| All requests of the first load | 76 | 77 | 76 |
| Policy violations and console errors | 0 | 0 | 0 |
| Offline reload | works | works | works |
| Offline after an update | new style | new style | new style |
| UI specs, red of 1,040 | 0 | 1 | still running |
| Architecture rules, red of 585 | 0 | 0 | 0 |
| Literal colours outside the tokens (ADR-064) | 0 | 0 | 0 |
| Lines with `::deep` | none | 49 | none |
| Elements added to the markup | none | 2 | none |
| Rules naming Capture left once its folder is out | not tried | 3 | 0 |

- Size of option 3, compressed one by one: shared part 3,418, Capture 609, Focus 1,697, together 5,724 bytes, against 4,716 for the joined `app.css`.
- The red spec of option 1 is `The_editor_brings_no_styles_of_its_own_into_the_page...` (`NoteEditorStylesScreenSpecs`): it lists the style files a page may have, and the bundle is a new one. It would need a new line in that list.

## What the order of the rules depends on

- **Option 1:** the bundle's `<link>` comes after `app.css`. Inside the bundle the SDK sorts by path (`ConcatenateCssFiles` in the SDK source; the docs do not state it). The added attribute makes every feature rule stronger than on main, so a rule that had no effect can start to have one (table 1).
- **Option 2:** shared rules first, then the features by path. A feature wins over a shared rule of equal strength, as on main. Class names are not protected: two features that use one name affect each other.

## When a feature's folder is taken out

- Capture's folder was taken out in both options, with its lines in `OutlinePage.razor` and `_Imports.razor`, and the app published. Its styles were gone, also in a build on top of an earlier one (tried for option 2). Option 1 leaves the three rules that move the capture button, since a component's styles cannot reach `.screen`, which belongs to another component.
- In option 2, Focus sets custom properties (`--floating-button-end`, `--floating-button-bottom`, `--floating-button-anchor`) and Capture reads them, so neither names the other. These names are a contract between features. The same is possible in option 1, but the rules that set them would still lie in `app.css`.
- Focus was not taken out as a whole: the outline uses its components for formatted notes. Eight `.note-…` classes of the note editor (such as `.note-heading`) stay in `app.css` in both options, because they share their look with formatted text.
- Outside the styles, Capture is still named in `EditingToolbar`, `ToolbarPlace`, `TestIds`, `BrowserPage` and `OutlinePage`.

## Consequences and risks

- **Option 1:** ready-made and documented, and class names cannot clash. But a class handed to a child component (`FocusKeepingButton`, `TitleField`, `EditingToolbar`) is not reached without `::deep` and an element of the component's own around it, which is where the two extra elements come from. That applies to every button made with `FocusKeepingButton`.
- **Option 2:** the rules stay as they are written on main. The join is `JoinStyles.targets`, with a few lines of C# inside. It uses two build tasks of the SDK (`DefineStaticWebAssets`, `DefineStaticWebAssetEndpoints`) found in the SDK's own files, not in the docs, so an SDK update can break it.
- The join went wrong twice on the way. First it wrote its result into `src/` and joined it into itself on the next build; the architecture rules found that. Then the published app was right while the development server, which the UI specs use, served the file without the features; the UI specs found that.
- A path in `url(...)` in a joined file counts from `css/app.css`, not from the feature's folder. `WebFontRules` looks only under `wwwroot`, so it would not see a font named in a feature's file.
- In both options, a rule for several classes had to be split five times, so a few declarations now stand in the shared file and in a feature.

## Converting the rest

Table 3: the lines left in `app.css` with option 2, sorted by the words in their selectors, so approximate.

| Part | Lines | Where it would go |
| --- | --- | --- |
| Rows and marks | 257 | `Outline`; capture uses the rows too |
| Sheets | 165 | shared: Export, Import, app log and Focus use them |
| Formatted text | 141 | shared by Outline and Focus; belongs with the formatting |
| Menus | 110 | shared |
| Bars and tools | 104 | shared |
| Import (progress band, file name) | 78 | `Import` |
| Page, fonts, top bar | 73 | shared |
| App log | 30 | `Diagnostics` |
| Message | 27 | shared |

- Import and the app log can move at once. Export has no styles of its own. The rows can move only when capture no longer borrows them from the outline.
- Shared parts would get folders when the framework gets its parts (ADR-105); until then they stay in `app.css`.
- `codemirror.css` was left alone. It belongs to the note editor, and a spec names it.
- **`AGENTS.md` section 4b:** the sentence "one `app.css`, no CSS isolation" would change in both options: for option 1 to allow isolation, for option 2 to "a feature's styles lie in its folder and are joined into `app.css`".
- **ADRs:** none has to change. ADR-064 and ADR-045 hold as they are, and ADR-105 already asks for a feature's files in its folder.
- **Checks to add:** `app.css` names no class of a feature; a feature's file names no class of another; no class name in two features (option 2); a spec that the joined file reaches the page (option 2).

## Not checked

- Firefox and Safari. For browsers without anchor positioning, option 2 has a guard (`@supports`) that was never run.
- The app's own service worker, which does not exist yet, and its update with consent (ADR-036).
- A real phone, a real on-screen keyboard, other languages, landscape phones, dragging, the import sheet and band, the app log sheet, the message after capturing: not in the pictures. The UI specs cover part of these.
- `dotnet watch` with a changed style, builds on Windows, and the time the join adds to a build.
- An AOT build, and the size with all features converted.
- CSS layers (`@layer`), which could make the order explicit in option 2.
