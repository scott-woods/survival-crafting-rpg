---
name: build
description: Implement an approved spec
disable-model-invocation: true
argument-hint: "[spec file]"
---
Spec: $ARGUMENTS

1. Read the spec and the code it touches.
2. Show a short plan: files, scenes, what goes in core/, what I do in the editor. Wait for my OK.
3. Implement in small steps, with tests for core/ logic.
4. Run the checks in CLAUDE.md and fix failures.
5. Give me a playtest checklist. Don't mark the spec done; that's /wrap.
