# Spike: the scenarios that name a feature

Disposable; never merged. It shows what `docs/design/2026-12-29-scenarios-that-name-a-feature.md` proposes: the first commit holds that change, this folder the trials. The second commit tries the findings of `docs/reviews/2026-12-29-what-the-red-tests-say-review.md` on top; the ten menu scenarios keep the stand-in until the owner has answered. The last commit moves the Markdown reader out of `Formatting` into its own shared folder `Markdown`, which settles five known breaches, and `VisibleCharacters` into `General`, which settles the last one of Export. Without Export, `FeatureRules` is therefore green.

- `trial.sh invented <new folder>`: an invented feature "Tags" comes (`invented-feature/`). Expected: every test green.
- `trial.sh without-export <new folder>`: Export goes, no list is touched. Expected red: `FeatureNameRules`, `FeatureChangeRules`; three classes or scenarios are left out because they cannot build.
- `python3 -I faults.py <new folder>/work`: 15 planted faults. Expected: all found, with Export and without.

`ReplayBudgets` measures time and may fail beside other load.
