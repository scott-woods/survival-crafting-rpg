# Project
Solo-developed game in Godot 4 (.NET), C# first. Details: @docs/vision.md

- Godot version: 4.7.2 (.NET build), game targets net8.0
- Game .csproj: `Survival Crafting Rpg.csproj`
- Main scene: `world/main.tscn` (instances `world/cottage/cottage.tscn`)

## Roles
- I own design and all creative work: art, sound, music, writing, game feel.
- You help with architecture and code.
- Never generate or edit art or audio, or write in-game text. When a feature needs one,
  use an obvious placeholder (ColorRect, "TODO_TEXT", silence) and add a line to
  docs/asset-wishlist.md.
- Don't invent mechanics or content. If the spec doesn't say, ask.

## How we work
- One feature at a time, from a spec in docs/specs/. Small fixes need no spec.
- Build only what the current spec says. New ideas go in docs/ideas.md.
- Don't design for features that don't exist yet.
- Read docs/architecture.md before adding a system.

## Code
- C#. Use GDScript only if C# can't do it well, and say why.
- Game rules go in core/ (plain C#, no Godot references) with tests.
- Nodes handle input, rendering, physics and audio, and call into core/.
- Tunable numbers are [Export] fields or Resources, so I can change them in the editor.

## Verify before saying it works
- `dotnet build "Survival Crafting Rpg.csproj"`
- `dotnet test tests/Core.Tests`
- `godot --headless --path . --quit-after 120` (check output for errors)
  - `godot` is not on PATH. Use
    `C:/Development/Projects/Games/Godot/4.x/Godot_v4.7.2-stable_mono_win64/Godot_v4.7.2-stable_mono_win64_console.exe`
You can't judge how it looks or feels. Tell me exactly what to playtest.
