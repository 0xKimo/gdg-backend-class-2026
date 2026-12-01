#!/usr/bin/env bash
# Scope guard for student pull requests.
#
# Usage: check-scope.sh <pr-author> <base-ref>
#   <pr-author>  GitHub login of the person who opened the PR
#   <base-ref>   branch the PR targets (for example "main"); compared as origin/<base-ref>...HEAD
# Optional env var INSTRUCTORS: comma-separated GitHub logins that are exempt (the repo variable INSTRUCTORS).
#
# A student PR may change exactly ONE file: src/ClassWall.Core/Students/<Class>.cs where
#   - <Class> is the PR author's username (hyphen -> underscore, leading digit -> U prefix, case ignored)
#   - the file declares "class <Class>"
#   - GitHubUsername in the file equals the PR author (case ignored)
set -euo pipefail

author="${1:?missing PR author}"
base="${2:?missing base ref}"
folder="src/ClassWall.Core/Students"

fail() { echo "::error::$*"; exit 1; }

# Instructors are exempt from the student rules.
IFS=',' read -ra exempt <<< "${INSTRUCTORS:-}"
for who in "${exempt[@]:-}"; do
  who="$(echo "$who" | tr -d '[:space:]')"
  if [ -n "$who" ] && [ "${who,,}" = "${author,,}" ]; then
    echo "$author is an instructor: scope guard skipped."
    exit 0
  fi
done

mapfile -t changed < <(git diff --name-only --no-renames "origin/${base}...HEAD")
echo "Files changed in this PR:"
printf '  %s\n' "${changed[@]}"

[ "${#changed[@]}" -eq 1 ] || fail "A student PR must change exactly ONE file (yours), but this PR changes ${#changed[@]}. Remove the other changes."

file="${changed[0]}"
case "$file" in
  "$folder"/*.cs) ;;
  *) fail "You may only change a file inside $folder/ . This PR changes: $file" ;;
esac

class="$(basename "$file" .cs)"
[ "$(dirname "$file")" = "$folder" ] || fail "Put your file directly in $folder/ (no sub-folders)."
case "$class" in
  _*) fail "File names starting with _ are reserved (the template). Rename your copy to your GitHub username." ;;
esac

expected="${author//-/_}"
case "$expected" in
  [0-9]*) expected="U$expected" ;;
esac
[ "${class,,}" = "${expected,,}" ] || fail "The file name must be your GitHub username. Expected ${expected}.cs (capital letters do not matter) but found ${class}.cs."

[ -f "$file" ] || fail "$file was deleted. Students may not delete files."

grep -Eq "class[[:space:]]+${class}([[:space:]]|:|$)" "$file" || fail "$file must declare a class named exactly '${class}' (same as the file name)."

declared="$(grep -E 'GitHubUsername' "$file" | grep -oE '"[^"]*"' | head -n1 | tr -d '"' || true)"
[ -n "$declared" ] || fail "Could not find your GitHubUsername in $file. Fill in: public string GitHubUsername => \"your-username\";"
[ "${declared,,}" = "${author,,}" ] || fail "GitHubUsername in the file is '$declared' but the PR author is '$author'."

echo "Scope OK: $file belongs to $author."
