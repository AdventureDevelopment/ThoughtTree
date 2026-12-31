# Review of claude/export-stored-events at c40d542

Report of an independent reviewer of #104, 2026-12-31, unchanged below. It had the rules, not the plan. The owner had findings 1, 4, 5, 6 and the name in the code of 7 fixed in #104; 2, 3 and the doubts are in "The client framework, in small slices" in `docs/plan/next-work.md`.

## Answer

Yes, I would merge it after one change: add a test for "starts over when an older event arrives late" (finding 1). I found no case in which Export gives a wrong answer in the app as it is. No accepted scenario or assertion from main was changed.

## Findings, most serious first

1. **BEFORE THE MERGE. No test protects the owner's rule "starts over".** src/ThoughtTree.Domain/Outline/EventLogChange.cs:25.
   Tried: I made FromTheStart keep the old answer instead of beginning with the empty one. Domain.Specs, Domain.Properties and Client.App.Specs all stayed green. Export cannot show the mistake, because reading the whole log again on top of the old answer gives the same result. A feature that counts or collects would count events twice.
   Smallest change: one Domain spec. Receive clocks 1 and 7, then a late 5, collect what is read, expect 1, 5, 7. I wrote it in a copy: it passes on the branch and fails on the planted mistake.
2. **Later, before a second feature. An exception in one feature makes the features after it lose that event for good.** TreeInMemory.cs:118 (Keep), FeatureProjections.cs:15.
   Tried: the first projection throws once during an export. The tree has the event, but Export never learns of it, also not with the next event. Export asked the log itself before, so this could not happen. Today only Export is registered and I see no way for it to throw.
   Smallest change: remember per projection the log it last took successfully, and work out its change from there.
3. **Later, before a second tree. A change does not say which tree it belongs to.** IFeatureProjection.cs:7.
   Tried: two trees on one ExportProjection, used in turn. After an event in the second tree and one more in the first, Export says the first tree's device has never exported. The app has one tree today, so this cannot happen yet.
   Smallest change: one set of projections per tree.
4. **Later. Nothing notices if the app hands out the whole log on every change.** TreeInMemory.cs:122.
   Tried: ChangeSince(Projector.Empty) in Keep passes the Domain specs, the properties and Client.App.Specs. The budget test does not go through TreeInMemory (read). With 100,000 events each edit would then cost about 13 to 39 ms per feature on this machine.
   Smallest change: let the collecting test projection also record how many events each change brought.
5. **Minor. The spec host names Export without need.** SpecHostProgram.cs:27.
   Tried: without that line all 86 Export UI specs pass. If each feature copies it, a new feature touches one more existing file (M4). Smallest change: remove it.
6. **Minor. Projector.ChangeSince is public and throws ArgumentOutOfRangeException when the older log is the longer one** (Projector.cs:87). Tried. No caller does this. Smallest change: answer FromTheStart in that case.
7. **Minor, names (read).** The glossary defines Projection as "the tree rebuilt by replaying events"; ExportProjection is something else. The owner's decision uses the wider word, so widen the glossary row. In Device.cs "features" is the log, while in OutlineScreen and TreeInMemory it is what hands out changes; "changes" would be clearer there.
8. **Already on main:** ExportingSpecs.cs:89 uses "?.Format.ShouldBe", which also passes when there is no export at all.

## Planted mistakes

Found by specs or properties: late events treated as new ones; last known event handed out twice; first new event lost; first export wins over the latest; device not remembered; import not handed out; single event not handed out; only the first projection served; change measured from the new log; warning always short.
- Three of these (event handed out twice, import not handed out, only the first projection served) are found only by the two scenarios in ReadingDomainEventsSpecs. Keep those.

Found only by the budget test: always starting over in ChangeSince.
Found only by UI specs: registering a second, separate ExportProjection in Features.cs (4 failures).
Found only because a printed type name changed: a late event labelled AddedAtTheEnd.
Not found: findings 1 and 4.

## Second feature: tags

I wrote two events, a projection in Domain, a TagProjection and one line in Features.cs. It builds without warnings, the architecture rules pass (585), and a late removal gives the right answer. The reading side of the contract works as it is. What got in the way:
- The tree reports both tag events as "unknown event type", because Projection.cs names every event (M8, known as open).
- A feature cannot write its own event: TreeInMemory.Write is private and has one method per event (read).
- A feature gets events but not the tree, so it cannot tell whether a tagged item exists or is archived (read).
- Every feature repeats the same Take line and must pass its own empty state. If a feature gave only "empty" and "apply" and the framework kept the state, starting over could not be done wrongly.

## Cost with 100,000 events (measured here, not in the browser)

- New event at the end: 1 to 6 microseconds for Export. No worry.
- Late event near the end: 21 to 40 ms for Export, about 0.5 ms for the tree, which has checkpoints. This follows from the owner's decision and applies per feature. A late batch pays once; late events arriving singly pay each time.

## What makes me doubt the architecture itself

- Features are told each change once and nobody checks that they kept up. Findings 2 and 3 both come from this. Settle it before sync and several trees.
- IHandOutEventLogChanges is needed between tree and framework, not between feature and framework, which is what ADR-105 allows in Framework.Contracts. There every feature can also see and call it. It fits only while the tree lies in the outline.

## Good, keep

- PastExports: small, immutable, easy to read, and no longer searches the log each time the sheet opens.
- The feature cannot get "late or not" wrong by forgetting to ask; the change decides.
- One Keep method for single events and imports; the start is covered because the features are there before the first event.
- The property test with any pieces, any order and repeats.

## Not checked

- UI specs outside the Export folder and mutation tests: not run by me; CI is green for this commit.
- Browser speed and memory. A real late event in the running app (there is no sync).
- One planted mistake (asking for another device's export) did not compile; "always short" stands in for it.
- I did not open the excluded folders, commit messages or pull request text. The repository is unchanged; all trials were in copies.
