# How a feature learns from stored events: known patterns

Status: 2026-12-30, compared for the owner's choice; the owner chose B on 2026-12-31. Nothing is built. Code read at `21b2857`. **[I]** marks what I infer. Costs are reasoned, not measured.

TL;DR: Four combinations can carry the last export. They differ in who handles a late event and in which later features they carry. An event nobody names is an open question in all four.

## The problem

"Ideas was exported as OPML" is a stored event. Export wants two answers: the last format of "Ideas", and whether this device has exported before. Events have an agreed order across devices (ADR-014). The phone may export "Ideas" as OPML on Monday while offline, and the laptop as Markdown on Tuesday. If Monday's event reaches the laptop on Wednesday, Markdown must stay the last format.

**How the tree does it:** `Projector` keeps all events in order and a saved tree after every 1,000. For a late event it returns to the last saved tree before it and applies everything after that again.

**Export** walks through all events in memory for each question.

**Late events do not reach the app yet:** it has no sync, and its own events go at the end.

## Question 1: how does a feature learn it?

- **It asks.** Opening the sheet searches the events for the last export of "Ideas". Marten calls this [live](https://martendb.io/events/projections/).
- **It is told.** The core calls out "Ideas was exported as OPML", and Export notes it. .NET has [IObservable](https://learn.microsoft.com/en-us/dotnet/api/system.iobservable-1); it promises no order.
- **Its own projection, run by the core.** Export supplies one function: old note plus event gives new note. [Redux](https://redux.js.org/api/combinereducers) calls every such function for every action; one that does not know it returns its old state. [LiveStore](https://docs.livestore.dev/building-with-livestore/state/materializers) registers functions by event name and runs them in log order.
- **Also found: the core keeps an index** of events by kind: a faster form of asking [I].

## Question 2: what if an event arrives late?

- **Start over:** throw the note away and read all events again ([Fowler](https://martinfowler.com/eaaDev/EventSourcing.html): complete rebuild).
- **Saved point and replay:** as the tree does ([Fowler](https://martinfowler.com/eaaDev/RetroactiveEvent.html), for events out of order).
- **Order does not matter:** Export notes "OPML, Monday" and replaces it only by an entry with a higher place. [Actual Budget](https://archive.jlongster.com/using-crdts-in-the-wild) compares times this way (post of 2019) [I]. [Automerge](https://automerge.org/docs/reference/documents/conflicts/) also keeps the losing values.
- **Also found: undo, then redo.** LiveStore records what each event changed and reverses it ([package 0.5.1](https://www.npmjs.com/package/@livestore/common), `MaterializationJournal.ts`). [Replicache](https://doc.replicache.dev/concepts/how-it-works) rewinds and replays its pending changes. In both a server sets the order; ours does not.
- **Also found: corrections.** "Minus the old, plus the new" ([Differential dataflow](https://github.com/TimelyDataflow/differential-dataflow)).

The last two only pay when replaying is too slow, so they are left out below [I].

## The four combinations

### A. Ask, keep nothing

- **To build:** least; the questions move into Export's folder, as in #100. Later features write their own search.
- **Who can get it wrong:** hardly anyone; the events are always in order.
- **Cost:** nothing per event, late or not, and no memory; one walk through all events per question.
- **Carries:** both export answers. **Breaks** where every visible row asks (tags, relations): one walk per row, unless the core adds an index.
- **Differs from the queue entry**, where a feature "hears" stored events.

### B. Own projection, start over

- **To build:** the contract, the list, and a signal "the order before you changed". Later features write one function.
- **Who can get it wrong:** the core, if it misses the signal. Features need not know about lateness.
- **Cost:** one small step per new event; a full pass for a late one. Memory: one note per feature.
- **Carries:** export, tags, relations. **Weak** when late events often reach a large tree. **Breaks** at rules that need the tree of that moment, such as "not applied if the thought did not exist yet" [I].

### C. Own projection, saved points

- **To build:** most; the core keeps each feature's note beside each saved tree. Later features write one function.
- **Who can get it wrong:** the core, once for all; a feature, if it changes its note in place.
- **Cost:** one small step per new event; a late one costs the events after the saved point, as for the tree.
- **Memory:** about 100 saved notes per feature at 100,000 events; persistent collections share what did not change.
- **Carries:** export, tags, relations, and rules that need the tree of that moment.

### D. Told once, order does not matter

- **To build:** the contract and the list. Later features design their note so that order cannot matter.
- **Who can get it wrong:** every feature. "The last one I heard wins" looks right until the first late event.
- **Cost:** one small step per event, late or not. Memory: one note per feature, with each entry's place.
- **Carries:** export; tags and relations added and removed; conflicts, if all competing values are kept. **Breaks** where B does. Joined tags need care [I].

## The same in all four

- **Undo:** writes ordinary new events (ADR-059) and skips exports (ADR-078); features do nothing special.
- **Moved or archived ends of a relation:** it names ids; whether it shows is asked of the tree [I].
- **Start of the app:** once the store is built, a normal start loads a saved tree and only the newest events; reading everything is far slower (spike 1 report, section 2.1). All four then need the older events, or a saved note (A: a saved index).
- **Going back later:** easy while notes live in memory. Only saved notes would depend on the choice; they are throwaway (ADR-002).
- **Feature taken out (M5):** its note goes, its events stay. Put back, it needs all events once.
- **Events nobody names (M8):** unless `Projection` names the export event, it reports it as unknown (ADR-016). The reference model names it too (rule 31). #100 tried a common kind for events that only record; LiveStore has [one central setting](https://docs.livestore.dev/building-with-livestore/events).
- **Feature names in the core (M6, M7):** none needed for the answers; the log's `TreeLines` still names the event.

## Rules in the way

- **ADR-027 and ADR-105:** calculation belongs in Domain, the framework's contracts in the client, which Domain cannot see. For B and D, a thin part in Client.App can connect Export's function in Domain [I]. For C, the saved points lie in Domain, where ADR-105 names no place for a contract; or Client.App keeps its own.
- **ADR-053:** Domain has no ports. Whether C's contract is one is open.
- **Import:** it replaces the whole projector and reports only a count; B, C and D must hand over those events too.

## The specs

- **The 39 scenarios of #103 and the older app and screen specs:** none calls the two questions directly; all can stay word for word in all four [I].
- **Four lines in Domain's `ExportingSpecs.cs` (89, 92, 109, 110) and one in `ExportPointProperties.cs` (57)** do. In A they stay, as in #100. In B, C and D they change, or a second way to the answer is kept for them.
- **No spec asks for the last format after a late export.** All four need one.

## Not checked

- Nothing was built, run or timed.
- How often late events will come, and what the connection map needs.
