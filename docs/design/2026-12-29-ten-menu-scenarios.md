# The ten menu scenarios: before and after

**The owner agrees with the ten changed scenarios (2026-12-29).** Tried on `claude/spike-scenarios`, not built; building them is not decided yet. Belongs to [the proposal](2026-12-29-scenarios-that-name-a-feature.md).

**The same for all ten:** the title and the When step stay; each checks only what its title says. Until now, each compared the whole menu, for example "[Focus], Export, Import" (brackets: highlighted). So each new entry turned all ten red. Now they need no feature. Numbers 7, 9 and 10 run with a planted entry of a neutral name, so they notice when what a feature offers is missing or in the wrong place.

**What nobody would find afterwards** (planted, and all app and browser scenarios run):

- entries missing only when the menu is opened out of a title that is being edited or written (5, 6)
- entries missing only when the note has a picture (8)
- in Focus, the menu opening with another entry than Focus highlighted (10)

The code has no special case for any of the three today. Each scenario still finds a planted fault its own title is about.

## Moving in the menu

**1. The next entry of the item menu is Open link after Focus** (D-70)
- Then, unchanged: "Open link is highlighted"
- Check before: the whole menu, Open link highlighted. After: Open link is highlighted.
- No longer notices: a missing or additional entry.

**2. Moving past the last entry of the item menu returns to the first** (D-70)
- Given before: "its item menu open on Import". After: "its item menu open on its last entry".
- Then, unchanged: "Focus is highlighted again"
- Check before: the whole menu, Focus highlighted. After: Focus is highlighted.
- No longer notices: a missing or additional entry.

**3. The previous entry from Focus is the last entry** (D-70)
- Then before: "Import is highlighted". After: "the last entry is highlighted".
- Check before: the whole menu, Import highlighted. After: the last entry is highlighted, whichever it is.
- No longer notices: that Import is the last one. D-167 puts Archive there later.

## Opening the menu

**4. The item menu opens on the selected item** (D-167)
- Then, unchanged: "the item menu is open"
- Check before: the whole menu. After: it is open, on "Ideas". The item is new in this check.
- No longer notices: a missing entry on an item without a link. The scenarios of Export and Import do.

**5. Opening the item menu while editing a title saves it and opens the menu on its item** (D-202)
- Then, unchanged: "'Ideas and plans' is saved and selected, with the item menu open"
- Check before: title, selection, the whole menu. After: title, selection, menu open.
- No longer notices: an entry missing only when the menu is opened out of a title.

**6. Opening the item menu while writing a new title saves the new item and opens the menu on it** (D-202)
- Then, unchanged: "'Travel' is saved and selected, with the item menu open"
- Check before and after: as in 5.
- No longer notices: as in 5, for a new title.

**7. The item menu offers Open link after Focus when the note holds a link** (D-70)
- Then before: "the item menu offers Focus, highlighted, Open link after it, then Export and Import". After: "the item menu offers Open link right after Focus".
- Check before: the whole menu. After: the first two entries are Focus and Open link.
- No longer notices: what follows after them. The one test does.

**8. A note with a link only in a picture offers no Open link** (D-70)
- Then before: "the item menu offers Focus, Export and Import, and no Open link". After: "the item menu offers no Open link".
- Check before: the whole menu. After: Open link is not in it.
- No longer notices: another entry missing when the note has a picture.

**9. No second import is offered while one is being added** (D-204)
- Then, unchanged: "Import is not in it"
- Check before: the menu is Focus and Export. After: compared with the menu before the import, exactly Import is gone.
- No longer notices: an additional entry, and which one is highlighted.

**10. In Focus the item menu of an item offers the same entries** (D-202)
- Then before: "the item menu offers Focus, highlighted, Export and Import". After: "the item menu offers the same entries as in the outline".
- Check before: the whole menu. After: the menu in Focus equals the one in the outline.
- No longer notices: which entry is highlighted.

## New beside them

**What a feature offers stands before Import in the item menu** (D-59, D-167), with the planted entry. Until now only Export's place proved this. It goes when Import becomes a command of its feature; the one test then checks the order.

## The one test

**The item menu shows everything the features offer, in the decided order** (D-59, D-167)
- **It asks the features** (owner, 2026-12-29), not the menu: each registered command says whether it is available for the item. Those that are must show, once. Only the outline's own are named: Focus, Open link, and Import until it is a feature.
- It names what is wrong, for example "Export is missing".
- A new feature needs no line in it. A feature taken off with its folder leaves it green.

**Who finds what** (planted):

- The menu drops an offered entry, shows it twice or in the wrong place: the one test.
- Export's line is gone from `Features.cs`, its folder is there: `FeatureChangeRules` and Export's browser scenarios.
- Export registers no menu entry: Export's own scenarios.

The one test cannot find the last two. So each feature needs a scenario that opens it from the menu.
