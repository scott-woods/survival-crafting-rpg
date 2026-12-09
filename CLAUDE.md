# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

2D survival-crafting RPG in Godot 4.7 with C# (.NET 8, `Godot.NET.Sdk/4.7.2`), Forward Plus renderer. Pixel-art setup: 480x270 viewport, `canvas_items` stretch, nearest texture filter, physics interpolation enabled. Main scene: `world/main.tscn`.

## Commands

There is no test suite or linter configured.

- Build C#: `dotnet build "Survival Crafting Rpg.csproj"` (Godot also builds on editor launch/focus; new `[Export]`/`[GlobalClass]` types only appear in the editor after a build).
- Run: open in the Godot editor (F5), or `godot --path .` with a Godot 4.7 .NET binary.

## Architecture

Code is global-namespace C# under `src/`, `components/` and `entities/`; scenes (`.tscn`) sit next to their scripts. Each `.cs` has a Godot-generated `.cs.uid` file; commit these together.

- **Data-driven items/recipes/dialogue.** `ItemDef` (and `WeaponDef` subclass, with `AttackStep[]` combo steps), `Recipe`/`Ingredient`, and `Conversation`/`DialogueLine`/`Character` are `[GlobalClass]` `Resource`s. Instances are authored as `.tres` in `data/` (items, recipes, dialogue, audio). Add content by creating resources, not code.
- **Components** (`components/`): small reusable nodes attached to entities: `Health`, `Hurtbox`, `Interactable`, `Interactor`, `Inventory`, `PickupCollector`, `RecipeBook`, `Inspectable`. Entities (`entities/`: player, breakable, chest, item_pickup, held_item, NPCs) are composed from these.
- **Combat flow.** `HeldItem` swings a weapon per its `WeaponDef`; hits are delivered via `Hurtbox.ReceiveHit(HitData)`. `HitData` is a `readonly record struct`, so `Hurtbox` exposes a plain C# `event` instead of a Godot signal (structs can't be signal args).
- **Interaction.** `Interactor` (on the player) point-queries the mouse position against physics layer 4 (`interactable`) and calls `Interactable.Interact` if within `InteractRange`.
- **Inventory.** `PlayerInventory` owns `Hotbar` (10) and `Backpack` (30) `Inventory` objects, tracks the selected slot, and raises C# events (`SelectedItemChanged` drives equipping `HeldItem`, `ItemDiscovered` unlocks recipes). `TryPickup` fills hotbar first, then backpack.
- **Decoupling via static events.** Cross-system communication uses static classes rather than node paths: `UIEvents` (open container / start conversation requests, consumed by UI), `Juice` (`ShakeCamera`, `HitStop` via `Engine.TimeScale`), and the `Audio` autoload (the only autoload; plays sounds, with `data/audio/ui_sounds.tres` + `UiSounds`). Prefer raising a static event over referencing UI from gameplay code.
- **UI** (`ui/`): HUD, inventory, slot, crafting menu, ingredient row, dialogue box, shared theme.

## Conventions

- Physics layers (names in `project.godot`): 1 world, 2 player, 3 hurtbox, 4 interactable, 5 pickup. Use `PropertyHint.Layers2DPhysics` for exported masks.
- Input actions: `up/down/left/right` (WASD), `run`, `attack` (LMB), `interact` (RMB), `hotbar_next/prev` (wheel), number keys select hotbar slots, `inventory`, `crafting`, `dialogue_advance`.
- Y-sorting is enabled for world entities (recent commit); keep new entities' origins at their feet.
