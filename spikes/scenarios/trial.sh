#!/usr/bin/env bash
# usage: trial.sh <invented|without-export> <new folder outside the repository>
# Builds a throwaway repository whose main is the committed state here, and in its clone runs the trial. Touches nothing else.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd); root=$(git -C "$here" rev-parse --show-toplevel); trial=$2
mkdir "$trial" "$trial/main"; git -C "$root" archive HEAD | tar x -C "$trial/main"; cd "$trial/main"
git init -q -b main; git add -A; git -c user.name=trial -c user.email=trial@example.org commit -qm main
git clone -q "$trial/main" "$trial/work"; cd "$trial/work"; git checkout -q -b trial
if [ "$1" = invented ]; then
  cp -r "$here/invented-feature/." .
  sed -i 's/^        new Export.ExportFeature(),/        new Tags.TagsFeature(),\n&/' src/ThoughtTree.Client/Features.cs
  python3 -I eng/feature-changes/feature_changes.py branch
else
  git rm -rq src/ThoughtTree.Client/Export src/ThoughtTree.Client.App/Export
  sed -i '/new Export.ExportFeature(),/d' src/ThoughtTree.Client/Features.cs
  shared='ReadingDamagedFiles|ReadingMarkdownFromElsewhere|ReadingOpmlFromElsewhere|ReadingOwnFiles|RecognisingAFile|WritingMarkdown|WritingOpml|UntrustedFileProperties|RoundTripProperties|PrintingRules|DeepDocumentBudgets'
  git ls-files tests | grep /Export/ | grep -vE "$shared|ThoughtTree.Domain.(Specs|Properties)" | xargs git rm -q
  # The three exceptions, which cannot build without Export
  git rm -q tests/secure/ThoughtTree.Client.App.Properties/{Import/ImportRoundTripProperties,Diagnostics/AppLogPrivacyProperties}.cs
  python3 -I "$here/leave_out_the_tutorial_export.py"
fi
dotnet restore ThoughtTree.slnx --locked-mode > /dev/null; dotnet build ThoughtTree.slnx --no-restore
echo "Now, in $trial/work: dotnet test ThoughtTree.slnx --no-build"
