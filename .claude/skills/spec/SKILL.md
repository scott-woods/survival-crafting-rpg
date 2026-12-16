---
name: spec
description: Turn a rough feature idea into a short spec
disable-model-invocation: true
argument-hint: "[rough idea]"
---
Idea: $ARGUMENTS

1. Read docs/vision.md, docs/architecture.md and the relevant code.
2. Interview me, a few questions at a time, about player-facing behavior and edge cases.
   Offer trade-offs, but design choices are mine.
3. If we can't answer something without trying it, suggest /spike instead.
4. Write docs/specs/NNN-name.md from docs/specs/_template.md. Keep it under a page.
   If it's too big for one or two sittings, propose a split.
5. Stop. No code yet.
