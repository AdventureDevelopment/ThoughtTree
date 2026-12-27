# Pile spike

Disposable. A copy of `spikes/together`: fewer forms, a pile of pages per pane, "sorting is on", and marks that wait until a title is finished. The result is in `docs/spikes/2026-12-27-pile.md`. Its preview for phone and tablet is below.

- Tests: `dotnet test Tests`
- Publish (needs `dotnet workload install wasm-tools`): `harness/publish.sh`; quicker, for the browser checks only: `AOT=false harness/publish.sh`
- Drive in Chromium: `node harness/browser.mjs`, `node harness/meetings.mjs` and the other scripts beside them
- Times: `node harness/measure.mjs <items> <rounds> <name=wwwroot> ...`
- Preview site: `./preview-site.sh <folder>` (AOT, the app's own headers), then check it with `node harness/preview.mjs <folder> <folder for screenshots>`

## Trying it on a phone and a tablet

Open the preview link and choose how many thoughts. A reload loses everything. To **write** in a title, tap it. To **select** it, tap to the right of it.

Repeat the steps marked 🦊 in Firefox for Android.

1. 🦊 **Write.** With 100 thoughts, tap "Rome in the rain", type a few words and press Enter.
   *Expect:* the line stays visible above the keyboard, no letter is lost, the new title stays, and an empty line opens below it. Known: the first tap on a title below only closes the empty line; tap again.
2. 🦊 **Leave in the middle of a mark.** Tap "The light of Lisbon", type ` @@wri`, switch to another app and come back.
   *Expect:* the title still reads `@@wri`, and there is no tag "wri". If there is one, please note it: the phone then took the switch for the end of writing, and only a real device shows that. Type `ting` and press Enter: the tag "writing" appears and the mark is gone.
3. **Tick.** Tap Select, then a circle, then the title of a thought with nothing inside, then a title with a ▾. Tap Done.
   *Expect:* the first two are ticked, the third one collapses, and no keyboard opens.
4. 🦊 **Map, Focus, Back.** Select "Rome in the rain" and tap Map. On the map tap "A book about walking" once, then Focus. Now use the device's own Back, twice.
   *Expect:* first the map again, with the book still selected, then the list where you left it.
5. 🦊 **Back at the start.** With nothing open, use the device's own Back once more.
   *Expect:* "You're at the start". If the browser goes to the start page instead, please note it: only a real device shows that.
6. **Two panes (tablet).** Tap a title on the right and type. With the keyboard open, tap Select on the left, then a circle there.
   *Expect:* the title on the right is saved and closed, and the circle on the left is ticked.
7. 🦊 **3,000 thoughts.** Go to the start page and open 3,000. Scroll, write a few letters, tick, collapse, and go to a map and back.
   *Expect:* it opens within some seconds and typing keeps up. Coming back from the map is the slowest step.
8. 🦊 **Times.** After step 7 tap Times and take a screenshot.
   *Expect:* a number in every row. Nothing is sent; the screenshot is the only copy.
