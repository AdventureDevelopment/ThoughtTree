# Design notes

TL;DR: before the first spec of a work item that adds a type, a stored or synced state or an event, or makes warning signs 1 to 3 fire on a type it changes, the worker writes a design note here; a read-only design reviewer checks it against `main` for the warning signs below; a confirmed sign goes back to the worker as a design change; only an open decision or "restructure first" reaches the owner before the first spec. The owner's review of the pull request (ADR-035) stays as it is. The rules and their reason are in [ADR-097](../adr/ADR-097-design-step-and-two-step-review.md), when a note is needed in [ADR-098](../adr/ADR-098-design-note-only-for-new-state.md), and one note per pull request in [ADR-100](../adr/ADR-100-one-design-note-per-pull-request.md), and that the clean-code reviewer opens a note last in [ADR-107](../adr/ADR-107-reviewer-sees-the-plan-last.md).

Terms: **design note** (the worker's plan, one file per pull request, ADR-100), **warning sign** (a measured or judged code smell from the list below), **design reviewer** (the read-only agent that checks a design note; prompt in `.claude/commands/design-review.md`).

## Order

1. The sketch, where ADR-064 asks for one.
2. The design note, `docs/design/<date>-<topic>.md`, at most 1,000 words (`wc -w`, checked by `DesignNoteRules`), with details in the specs, the first commit of the branch (prefix `docs:`); one note per pull request, measured on `main` as the branch starts (ADR-100).
3. The design reviewer's check; then "go", design changes to the note, or "restructure first".
4. The specs, then the code (AGENTS.md section 4).

Needed only for a work item that adds a type, a stored or synced state or an event type, or makes one of warning signs 1 to 3 fire on a type it changes (ADR-098); for any other work item that adds behaviour or state the worker says in one line of the pull request why it needs no note. A change to docs only, to the harness or CI only, a fix without new state or a pure restructuring needs no note (ADR-097).

## Template

```markdown
# Design note: <feature>

- Queue entry and sources: <entry title>; D-n; ADR-0xx
- UX decisions: <each D-n of the feature with its status in `docs/ux-concept.md`: current, revised by D-m, superseded by D-m, or stale (names what a later decision replaced)>
- Behaviour: <one or two lines: what the user sees>
- Types that change: <type>: <responsibility it gains>; <lines now / limit>
- New types: <type>: <one-line purpose>
- State: new state <what, owned by whom>; possible combinations <list>; must not exist <list>; computed, not stored <list>
- Existing members that change: <count>: <names>
- What the UI receives: <new public members on the injected object>
- New events or stored formats: <none, or each one; each is an owner card>
- Specs that guard the types that change: <spec classes, or "none">
- Warning signs (measured, before -> after): <sign number: value -> value>, or "none"
- Alternative considered: <the known solution, from .NET, a library or a well-known app, where one exists and is not the plan; otherwise another one>, not chosen because <reason>
- Decisions for the owner: <none, or neutral cards: options with consequences and risks>
```

## Rules for the note

- A note is frozen once its pull request merges; the next pull request of the same feature writes its own note and names the earlier one (ADR-100).
- An owner's UI decision goes into its D-row of `docs/ux-concept.md` when it is made, rewritten to state the rule as it stands, with the latest owner date; the note names the D-n and does not restate it (AGENTS.md section 4).
- A new event type or stored format is irreversible once released: name each one, and each becomes an owner card (ADR-097).
- "Types that change" covers the spec helpers too (`Support/` of a spec project, `tests/support`).
- "UX decisions" lists every D-n of the feature's rows in `docs/ux-concept.md`, not only those the queue entry names; this keeps the concept current between full traces (card D of `docs/reviews/2026-12-12-ux-concept-trace.md`, owner, 2026-12-12).
- Measure the cheap signs first (1 to 3 and 7, with the measuring script of AGENTS.md section 6); measure the others by reading the code.

## Warning signs

Measured on the types the feature will change, on `main` before the change and as planned after it. Thresholds are starting values; a sign warns, it does not fail the build (ADR-097).

Large class:

1. Lines at or above 80 % of the size limit (`SizeRules`, `eng/size-limits.txt`).
2. 5 or more fields that are not `readonly`.
3. 25 or more public members.
4. God class: weighted method complexity (WMC) of 47 or more, and tight class cohesion (TCC) below 1/3, and more than 5 accesses to other objects' data (ATFD).
5. Cohesion without hub fields: leave out fields that over half the methods read, then group the methods by the fields they use; 2 or more groups means 2 or more classes.
6. Callers' view: the callers of the type use disjoint subsets of its public members.

Change pattern:

7. Divergent change: the type's file was changed by the last 3 merged changes under `src/` in a row (git history; the measuring script counts every merged change, the design reviewer discounts pure restructurings).
8. Repeated switches (shotgun surgery): 3 or more members of one type read the same mode or state.
9. Middle man: a third or more of the type's members only pass the call on.
10. Existing members changed: the feature edits 3 or more existing members to add its behaviour (open/closed).

Judged by the design reviewer, no number:

11. Temporal coupling: calls that work only in a fixed order.
12. Feature envy: a method that mostly uses another type's data.
13. Data clumps: the same 3 or more values passed together.
14. Combinations of state that should be impossible but can be represented.

## Restructure first

When the design reviewer finds a real sign that the feature would make worse, the outcome can be "restructure first" (ADR-097):

- The restructuring is its own pull request before the feature, from `main`, without new behaviour.
- It changes only the types the feature will change (AGENTS.md section 4b, "name what needs it").
- Before it starts, the worker lists the specs and tests that guard those types and adds the missing ones first; Client.App has no mutation tests, so a type there is guarded only by its specs.
- The feature's design note is then measured again on the new `main`.
