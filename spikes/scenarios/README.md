# Spike: the scenarios that name a feature

Disposable; never merged. It shows what `docs/design/2026-12-29-scenarios-that-name-a-feature.md` proposes: the first commit holds that change, this folder the trials. The second commit tries the findings of `docs/reviews/2026-12-29-what-the-red-tests-say-review.md` on top; the ten menu scenarios check only their title and know no feature (owner, 2026-12-29); one browser scenario carries "everything the features offer is there". The last commit moves the Markdown reader out of `Formatting` into its own shared folder `Markdown`, which settles five known breaches, and `VisibleCharacters` into `General`, which settles the last one of Export. Without Export, `FeatureRules` is therefore green.

- `trial.sh invented <new folder>`: an invented feature "Tags" comes (`invented-feature/`). Expected: every test green.
- `trial.sh without-export <new folder>`: Export goes, no list is touched. Expected red: `TreeEventWordRules`, `FeatureChangeRules`, both because `Domain/Export` keeps the stored event; three classes or scenarios are left out because they cannot build.
- `python3 -I ten.py <new folder>/work`: a fault for each of the ten, and three changes D-167 allows. Expected: each fault found; the ten stay green, except "No second import" once Import leaves the menu: it goes with Import, as does "What a feature offers stands before Import", which is also red once an entry comes after Import.
- `python3 -I offered.py <new folder>/work`: faults between what a feature offers and what the menu shows. Expected: each found; the output names the classes.
- `python3 -I faults.py <new folder>/work`: 15 planted faults. Expected: all found, with Export and without.

`ReplayBudgets` measures time and may fail beside other load.
