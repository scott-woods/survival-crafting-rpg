# Workflow (for you to refer back to)

## The loop
| Step | You type | What happens |
|---|---|---|
| 1. Spec | `/spec <rough idea>` | Claude interviews you and writes a short spec in `docs/specs/`. No code. |
| 2. Build | `/build <spec file>` | Claude shows a plan, waits for your OK, then codes and runs the checks. |
| 3. Playtest | (you play) | Note what's wrong or feels off. |
| 4. Wrap | `/wrap <spec file> <your notes>` | Fixes what's in scope, updates docs, suggests a commit message. |

- `/spike <question>`: a rough, throwaway prototype to answer "would this even be fun?"
- Small fixes: just ask.

## Getting the most out of Claude
- Start a fresh session for each feature (`/clear`). Anything that matters goes in the docs.
- Keep features small, one or two sittings. "Save the player's position and inventory", not
  "add saving".
- Read specs and plans before saying OK. Fixing a paragraph is cheaper than fixing code.
- For bugs: what you did, what you expected, what happened, and any error text.
- Give feel notes in plain words ("the swing feels sluggish"). Tune exposed numbers in the editor.
- Commit after each thing that works.
- Ask "why is it built this way?", and run `/code-review` before committing.

## Who does what
- You: design, art, sound, writing, game feel.
- Claude: architecture and code, with placeholders listed in `docs/asset-wishlist.md`.
- Claude can run builds and tests but can't tell whether it looks or feels right.

## Keeping the docs true
- New ideas mid-feature go in `docs/ideas.md`.
- When your mind changes, update the doc, or Claude keeps following the old version.

| File | Holds |
|---|---|
| `docs/vision.md` | The short summary, read every session |
| `docs/gameplay.md`, `docs/story.md` | The detail on gameplay, story and tone |
| `docs/architecture.md` | What the code does now |
| `docs/specs/` | One spec per feature |

## Suggested order (as of 2026-12-16)
1. Saving.
2. Death dropping your gear.
3. Day and night.
4. Power, as a spike first.
5. One small slice of the real game: base, one area, one enemy type, one character, one gate.

First command: `/spec saving and loading the game`
