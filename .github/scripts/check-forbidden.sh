#!/usr/bin/env bash
# Forbidden-API guard: student code runs inside visitors' browsers, so it may not touch files,
# the network, the console, processes, threads, or loop forever.
#
# Usage: check-forbidden.sh <pr-author> <base-ref>
# Checks only the Students/ files changed by the PR (never the template). Instructors (env INSTRUCTORS) are exempt.
# Lines that are entirely a // comment are ignored, so mentioning a word in a comment line is fine.
set -euo pipefail

author="${1:?missing PR author}"
base="${2:?missing base ref}"
folder="src/ClassWall.Core/Students"

IFS=',' read -ra exempt <<< "${INSTRUCTORS:-}"
for who in "${exempt[@]:-}"; do
  who="$(echo "$who" | tr -d '[:space:]')"
  if [ -n "$who" ] && [ "${who,,}" = "${author,,}" ]; then
    echo "$author is an instructor: forbidden-API guard skipped."
    exit 0
  fi
done

# Each entry: extended regex @@ explanation
rules=(
  'System\.IO@@files and folders (System.IO)'
  'System\.Net@@the network (System.Net)'
  'System\.Diagnostics@@processes and diagnostics (System.Diagnostics)'
  '\bProcess\b@@starting processes'
  'Thread@@threads (Thread, Threading)'
  '\bTask\.(Run|Delay|Factory)@@background tasks'
  '\bConsole\b@@the console (Console)'
  'while[[:space:]]*\([[:space:]]*true[[:space:]]*\)@@an endless loop (while (true))'
  'for[[:space:]]*\([[:space:]]*;[[:space:]]*;[[:space:]]*\)@@an endless loop (for (;;))'
  'System\.Reflection@@reflection'
  '\bEnvironment\.@@the Environment class'
  'DllImport@@native code'
  '\bunsafe\b@@unsafe code'
)

mapfile -t files < <(git diff --name-only --no-renames --diff-filter=AM "origin/${base}...HEAD" -- "$folder")
status=0
for file in "${files[@]:-}"; do
  [ -n "$file" ] || continue
  case "$(basename "$file")" in _*) continue ;; esac
  stripped="$(sed -E 's:^[[:space:]]*//.*$::' "$file")"
  for rule in "${rules[@]}"; do
    pattern="${rule%%@@*}"
    what="${rule#*@@}"
    if hits="$(printf '%s\n' "$stripped" | grep -nE -- "$pattern")"; then
      echo "::error file=$file::Not allowed: $what"
      printf '%s\n' "$hits" | sed 's/^/    line /'
      status=1
    fi
  done
done

[ "$status" -eq 0 ] && echo "No forbidden APIs found."
exit "$status"
