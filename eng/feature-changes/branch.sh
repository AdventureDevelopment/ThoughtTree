#!/usr/bin/env bash
# The check of feature changes in the branch check, with the script as it is on main, so that a pull request does not
# judge itself. A script that cannot run on main lets only a change outside src/ and tests/ through, such as its repair.
set -uo pipefail
stops=4
script=$(mktemp)
trap 'rm -f "$script"' EXIT

git show origin/main:eng/feature-changes/feature_changes.py > "$script" 2>/dev/null || cp eng/feature-changes/feature_changes.py "$script"
python3 -I "$script" branch
code=$?
if [ $code -eq 0 ] || [ $code -eq $stops ]; then
  exit $code
fi

echo "The check of feature changes could not run with the script of main."
code_changed=$(git diff --name-only origin/main -- src tests && git ls-files --others --exclude-standard -- src tests) || exit 1
[ -z "$code_changed" ]
