---
name: wrap
description: Close out a feature after playtesting
disable-model-invocation: true
argument-hint: "[spec file and playtest notes]"
---
$ARGUMENTS

1. Fix playtest issues that are in scope. Put new ideas in docs/ideas.md.
2. Update the spec to match what was actually built and set Status: done.
3. Update docs/architecture.md only if systems or their connections changed.
4. If I corrected you on something likely to recur, propose a one-line rule.
5. Run the checks, then suggest a commit message.
