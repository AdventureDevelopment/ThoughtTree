# Search for something ready-made for the client framework

Report of a read-only worker, 2026-12-30, unchanged below the line. No candidate was built or run in our app. It speaks
of four patterns and lists five. The choice about persisting is open: "The client framework, in small slices" in
`docs/plan/next-work.md`.

---

**Ready-made for the client framework? Report, 2026-12-30** (docs read at dbff99b)

**Answer:** I found no library that covers the rest and fits our ADRs. Most of the plumbing is already in .NET and Blazor; what stays ours are the contracts and parts, and four known patterns could shape them.

Marks: [S] read at the source, [M] measured by me, [N] not checked, [I] my inference.

**What the framework must do beyond Fluxor and Blazor** (D = client architecture draft, A = architecture.md)
1. Ask each feature what it brings, from one list; features removable: D 34, 283; A 119-120, 1157-1159
2. Take contributions (command, view, decoration, shortcut in the text, layout) without knowing the giver: D 86-95
3. Combine several answers: which look wins a spot, who says "selected item": D 106, 118
4. Fill places by name (pages, panes, sheets, menus): D 278-285
5. Offer commands with availability and number of items; menus and bars choose: D 61, 156, 287
6. Overlays, panes with a pile of pages, Back: D 187-189
7. Let features handle stored events, in order, and again when the order before them changed: D 234-244; A 125, 1161
8. Persist marked slices, with a version, per tree, the draft as safe as the tree: D 289
9. Log, message and undo listen without knowing a feature: D 271-276

**Already in .NET and Blazor** (no new package)
- **Dependency injection:** several registrations of one contract arrive as a list, in the order registered [S]. Covers the collecting in 1 and 2, not the rules. https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-registration
- **DynamicComponent** draws a component from its type: the drawing half of 4. A wrong name or value still shows only at run time [I]. https://learn.microsoft.com/en-us/aspnet/core/blazor/components/dynamiccomponent
- **SectionOutlet/SectionContent:** a named place, but only the last filler shows, and one outlet per name [S]. Fits "one replaces", not menus or lists. https://learn.microsoft.com/en-us/aspnet/core/blazor/components/sections

**Libraries looked at closely**
- **Blazwiz.UI** 0.9.6, Apache-2.0: closest in idea (offline Blazor PWA). Covers part of 1 and 4: features add components to fixed regions [S]. Not 2, 3, 5, 7. Risks: "unreleased (0.x)", first package 2026-11-04, one author named, .NET 10 build only, brings Bootstrap, sign-in and MVVM packages [S]; 67 KiB Brotli for its own DLL alone [M]. It would sit beside Fluxor but bring its own shell and look (against ADR-064), so hard to remove [I]. https://github.com/devoctomy/blazwiz
- **Fluxor.Persist** 6.11.0: part of 8, works beside Fluxor, easy to remove [I]. MIT in its repository, but the NuGet package states no licence, so our check may call it unknown. .NET 10 build, released 2026-12-28, one author named; 9 KiB [M]. In its code on `master` it starts saves without waiting for them and puts state back directly instead of by an event [S]; its README names no version or migration. That misses D 289. https://github.com/Tailslide/fluxor-persist
- **System.Composition** (Microsoft, MIT, 11.0.1): covers the collecting in 1 and 2, as injection does. Five DLLs, 96 KiB [M]; three of them are not marked trimmable [M]. Gives little beyond injection [I]. https://www.nuget.org/packages/System.Composition

Sizes: Brotli 11 (Node zlib) of the untrimmed DLL. The AOT code comes on top and is not measured.

**Patterns worth adopting, no library**
- **Each contract says how several answers combine** (3): CodeMirror's facets take the first by precedence, a list, or "any of them". It would have answered "at most one says it", which stopped the spike's app. https://codemirror.net/docs/guide/
- **A command is separate from where it shows** (5): VS Code places commands by menu entry and condition. Obsidian asks "can it run?" and checks again when it runs, since time passes between. https://code.visualstudio.com/api/references/contribution-points , https://docs.obsidian.md/Plugins/User+interface/Commands
- **A contribution is an interface, collected by whoever defines it** (1, 2): Theia, also by injection. Closest to our draft. https://theia-ide.org/docs/services_and_contributions/
- **Stored events** (7): LiveStore runs functions registered per event name, in log order, advises keeping them free of side effects, and has one central rule for unknown events. A removed feature's events need such a rule too (M5) [I]. Its order comes from a central server; ours does not. https://docs.livestore.dev/reference/state/materializers/
- **Back** (6): the browser's CloseWatcher closes the top overlay on Android's Back and on Esc; in all current browsers only since December 2026 [S]. It does not cover Back across pages and panes [I]. https://developer.mozilla.org/en-US/docs/Web/API/CloseWatcher

**Dropped**
- BlazorPluginArch: pages and services only; no licence found
- Piral.Blazor: MIT, but needs a JavaScript app shell and npm
- Oqtane: MIT; a whole CMS platform, client DLL 431 KiB [M]
- Vertiq: built on Fluxor, but no licence in the package or found in its repository; no .NET 10 or 11 build
- ABP: LGPL. Prism: own licence file, terms not read; no `Prism.Blazor` package on NuGet. HotKeys2: MPL-2.0. All need human approval (ADR-050)
- Cratis Scene: has contribution points, but its renderer is React
- Shiny.Mediator, Mediator, event aggregators: messages only, which Fluxor already carries
- Stateless: a state machine; the draft wants the import's steps in plain C#
- Marten: needs PostgreSQL. LiquidProjections: last release 2019. EventFlow, Eventuous: judged by their dependencies as built for servers
- Fluxor.Selectors: a trial from 2022, preview only

**Not checked:** no candidate was built or run in our app, with AOT or offline; real download growth; the code of Blazwiz beyond its README and API file; number of maintainers for most; open issues of Blazwiz and Vertiq; JupyterLab, Eclipse and Backstage only skimmed.

**For the owner, one real choice: persist (need 8)**
- **Our own**, as the draft says: fits version, per tree and the safe draft; we write and test it.
- **Fluxor.Persist:** less code at first; we would add version, per-tree saving and failure handling around it, clear the licence, and depend on one author.
The other needs leave no library to choose; which patterns go into the contracts can be settled when they are shaped.
