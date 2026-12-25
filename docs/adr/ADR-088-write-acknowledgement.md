# ADR-088: When a local write counts as saved

id: ADR-088 · status: Accepted · kind: constraint

applies_to: `src/ThoughtTree.Client*/**`

Owner decision 2026-11-25 (spike 1 decision 8, option B), accepted by the owner 2026-11-25; test rule, why line and the scope of `strict` (every store not listed as `relaxed`) changed by the owner the same day after the independent review; amends no ADR.

Why line marked by the owner 2026-12-03: its numbers carry source marks with spike, date and report section (card A of `docs/reviews/2026-12-03-spike-3-review-fixes.md`).

Why line corrected by the owner 2026-12-04: 900 kills and 40 closes, as in report section 2.3; "source marks" in the line above (E3 and G1 of `docs/reviews/2026-12-03-measurement-rule-docs.md`).

Why line corrected by the owner 2026-12-05: `relaxed` and the browser default named apart, table T5 in the mark (E1 of `docs/reviews/2026-12-04-measurement-rule-fixes.md`).

The app log added to the `relaxed` stores by the owner 2026-12-24 (design note `docs/design/2026-12-24-app-log.md`), written with an explicit `transaction.commit()`.

- **MUST** treat an event as saved (shown as saved, its draft cleared, its undo step recorded) only after the transaction that stores its envelope reports `complete`
- **MUST** write every local store with `strict` durability where the browser offers the setting, unless it is listed in the next rule; this covers events, tree access, device token, sync progress, the layout version, device settings and any new store
- **MAY** write only these rebuildable or short-lived stores with `relaxed` durability: snapshots, event blocks, search index, drafts, UI state, the app log with its on/off switch (ADR-051)
- **MUST** secure this with end-to-end scenario 8: after the app is killed while writing, no saved event is lost, no batch is half visible and the store opens; push gate in Chromium, nightly in Chromium, WebKit and Firefox

verify:

```bash
dotnet test --filter "ADR=ADR-088"
```

why: No data loss is quality goal 1; only `strict` covers an OS crash or power loss, which cannot be tested. Spike 1 found 0 losses in 900 desktop kills, 40 closes and 20 phone swipe-aways, but only 200 desktop Chromium kills ran with `strict` (the other Chromium kills with `relaxed`, Firefox and the phones with the browser default); there `strict` cost about 13 % write throughput (spike 1, 2026-11-25, report section 2.3 and table T5). Editing writes events at the end of an editing session, so the cost is small there, while drafts written on every keystroke stay fast; the cost for imports, which write many events at once, is not measured (open decision "Durability of imports").
