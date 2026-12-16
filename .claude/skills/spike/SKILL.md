---
name: spike
description: Quick throwaway prototype to answer a design question
disable-model-invocation: true
argument-hint: "[question to answer]"
---
Question: $ARGUMENTS

Build the roughest thing that lets me answer this by playing it. Put it all in spikes/
(on a git branch if it must touch real code). No tests, no architecture, placeholders only.
Afterwards, record what we learned in docs/ideas.md. Spike code is rewritten, never promoted.
