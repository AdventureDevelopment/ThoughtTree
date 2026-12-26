#!/usr/bin/env bash
# Proves that a component that touches a Domain type does not build. Each planted file must fail with the named error.
set -uo pipefail
cd "$(dirname "$0")/.."
result=0
while read -r planted error; do
  output=$(dotnet build Shell -nologo -v q --no-dependencies -p:Planted="$planted" 2>&1)
  if grep -q "Planted/$planted.cs.*error $error" <<< "$output"; then
    echo "ok   $planted does not build ($error)"
  else
    echo "FAIL $planted"; result=1
  fi
done <<< "NamesADomainType CS0234
ReadsADomainTypeFromAState CS0012"
exit $result
