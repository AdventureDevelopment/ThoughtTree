#!/usr/bin/env bash
# Runs the steps of the branch check (.github/workflows/checks.yml) locally, in the same order.
# Keep both in step when either changes.
set -euo pipefail
cd "$(dirname "$0")/.."

export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1

python3 -I eng/feature_check.py branch
dotnet restore ThoughtTree.slnx --locked-mode
dotnet build ThoughtTree.slnx --no-restore --configuration Release -warnaserror
eng/check-bundles.sh
if [ -z "${PLAYWRIGHT_BROWSERS_PATH:-}" ]; then
  eng/install-browsers.sh
fi
dotnet format ThoughtTree.slnx --verify-no-changes --no-restore
echo "== Tests: Specify"
dotnet test ThoughtTree.slnx --no-build --configuration Release --filter "Intent=Specify"
echo "== Tests: Secure"
dotnet test ThoughtTree.slnx --no-build --configuration Release --filter "Intent=Secure&FullyQualifiedName!~.Budgets."
echo "== Tests: Secure, budgets alone"
shopt -s nullglob
for project in tests/*/*.Budgets/*.csproj; do
  dotnet test "$project" --no-build --configuration Release
done
echo "== Tests: Confirm"
dotnet test ThoughtTree.slnx --no-build --configuration Release --filter "Intent=Confirm"
echo "== Verify report: tests/secure/ThoughtTree.Architecture.Rules/bin/Release/net11.0/verify-report.md"
