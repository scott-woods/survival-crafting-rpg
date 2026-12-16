# Architecture (describes what exists, not what might)

## Overview
- Godot 4.8 .NET, game assembly on net10.0, Forward Plus. 480x270 viewport, `canvas_items`
  stretch, nearest filtering, physics interpolation on.
- `world/main.tscn` instances `world/cottage/cottage.tscn`, which holds the player, HUD, lighting
  (`CanvasModulate` plus a lantern on the player), a chest, three breakable crates, a desk, one NPC
  and one slime. `world/starting_room/starting_room.tscn` is not referenced by the main scene.
- Game code is global-namespace C#. Scenes sit next to their scripts.

| Folder | Holds |
|---|---|
| `components/` | Reusable nodes attached to entities (plus `Inventory`, a plain class) |
| `entities/` | Player, enemy, crate, chest, pickup, held item, NPC and desk scenes |
| `src/` | Resource definitions, crafting, static services |
| `ui/` | HUD, inventory grid and slots, crafting menu, dialogue box, theme |
| `data/` | `.tres` content: items, recipes, enemies, dialogue, UI sounds |
| `core/`, `tests/Core.Tests/` | Godot-free rules and their tests. So far: saving |

## Systems
Each entry: what it does, where it lives, who it talks to.

### Player
- Movement, sprint, facing, animation, getting hit, death (fade, then reload the scene).
- `entities/player/Player.cs`, `ShakeCamera.cs`.
- Uses `Health`, `Stamina`, `Hurtbox`, `HeldItem`, `PlayerInventory`. Joins the `player` group.

### Inventory
- `Inventory`: fixed-size slot array; exchange (click), add, count, remove, space check.
  Raises `SlotChanged`.
- `PlayerInventory`: 10-slot hotbar and 30-slot backpack, selected slot, item discovery.
  Pickups fill the hotbar first.
- `components/Inventory.cs`, `entities/player/PlayerInventory.cs`, `src/items/`.
- `SelectedItemChanged` equips `HeldItem`; `ItemDiscovered` goes to `RecipeBook`.

### Items and loot
- `ItemDef` (and `WeaponDef`), `ItemEntry` (item and count, for authoring), `ItemStack` (runtime).
- `Loot.Drop` spawns `ItemPickup`s that pop out and bounce. `PickupCollector` pulls them into
  `PlayerInventory`.
- `src/items/`, `src/core/Loot.cs`, `entities/item_pickup/`, `components/PickupCollector.cs`.

### Crafting
- `RecipeBook` holds known recipes: known from start, or unlocked by first picking up an item.
- `Crafting` (static) computes the max craftable amount and moves ingredients and output between
  lists of inventories.
- `Recipe.Station` filters the menu. The C key opens station `"none"`; nothing opens any other.
- `src/crafting/`, `components/RecipeBook.cs`, `ui/crafting_menu/`, `ui/ingredient_row/`.

### Combat
- Player: `HeldItem` runs windup, strike, recovery from a `WeaponDef`, with a combo ending in a
  thrust finisher and a stamina cost. It sweeps a shape query and calls `Hurtbox.ReceiveHit`.
- Enemies: the `Hitbox` component, active during the strike, calls the same `ReceiveHit`.
- `HitData` carries damage, knockback, source position and impact. The receiver applies it to its
  `Health` and calls `Juice`.
- `entities/held_item/`, `components/Hitbox.cs`, `Hurtbox.cs`, `Health.cs`, `src/HitData.cs`.

### Enemies
- `Enemy` body with `EnemyStateMachine` and Idle, Chase, Attack, Stagger state nodes. Stats come
  from an `EnemyDef`. Chase is straight-line (no navigation).
- `entities/enemy/` (`slime/` inherits `enemy.tscn`), `src/enemies/`, `data/enemies/`.
- Finds the player through the `player` group; drops loot through `Loot`.

### World objects
- Crate (`Breakable`): takes hits, breaks, drops loot.
- Chest: own `Inventory`; asks the UI to open it.
- Desk and NPC: `Inspectable` starts a `Conversation`.

### Interaction
- `Interactor` (on the player) point-queries under the mouse on the `interactable` layer and calls
  `Interactable.Interact` if within `InteractRange`.
- `components/Interactor.cs`, `Interactable.cs`, `Inspectable.cs`.

### Dialogue
- `Conversation` is a list of `DialogueLine`s with an optional `Character` speaker.
- `DialogueBox` types lines out and pauses the scene tree while open.
- `src/dialogue/`, `ui/dialogue_box/`, `data/dialogue/`.

### UI
- `Hud` binds hotbar, backpack, chest panel, cursor stack, health and stamina bars, crafting menu
  and dialogue box.
- `ui/`. References the player's nodes through exports set in `cottage.tscn`.
- Receives open-container and start-conversation requests through `UIEvents`.

### Save
- One save, `user://save.json`. `core/Save/` holds the format (`SaveData`), atomic write and
  backup of unreadable files (`SaveStore`), and snapshot adjustments (`SaveRules`).
- `SaveManager` (`src/save/`, a node in `cottage.tscn`) applies the save on scene start and writes
  it on window close, on a timer, on respawn, and after a crate breaks, a recipe unlocks or a
  chest closes. It must stay after `YSort` and before `Hud` in the tree.
- Items and recipes are saved by resource UID; chests and crates by node path from the cottage.
- Finds chests, crates and pickups through the `chests`, `breakables` and `pickups` groups.
- Death reloads the scene, so it is a save followed by a load.
- To save something new: add it to `SaveData`, then to `Snapshot` and `Apply` in `SaveManager`.

### Static services
- `Audio` (the only autoload): one-shot sounds, plain or positional, on the SFX and UI buses.
- `UIEvents`: gameplay asks the UI for something without referencing it.
- `Juice`: hit-stop (`Engine.TimeScale`) and camera shake requests.
- `src/core/`. Note that `src/core/` is Godot code and is not the `core/` project.

## Physics layers
| # | Name | Used by |
|---|---|---|
| 1 | world | Walls, static bodies |
| 2 | player | Player body |
| 3 | hurtbox | Enemy and crate hurtboxes (hit by the player) |
| 4 | interactable | `Interactable` areas |
| 5 | pickup | Pickup sensors |
| 6 | player_hurtbox | Player hurtbox (hit by enemies) |
| 7 | enemy | Enemy bodies |

## Input
`up/down/left/right` (WASD), `run` (Shift), `attack` (LMB), `interact` (RMB), `hotbar_next/prev`
(wheel), number keys (hotbar), `inventory` (Tab), `crafting` (C), `dialogue_advance`
(LMB, Space, Enter).

## Where the code differs from CLAUDE.md
- Inventory and crafting rules live in the Godot project, not `core/`, and depend on the `ItemDef`
  resource. They have no tests.
- Some tunables are constants or literals, not exports: input buffer (`HeldItem`), pickup physics
  (`ItemPickup`), drop speeds (`Loot`), hit-stop and shake amounts.

## Decisions
Taken from code comments; the date is when they were written down here.

| Date | Decision | Why |
|---|---|---|
| 2026-12-16 | Items, weapons, recipes, enemies and dialogue are `Resource`s | Add content as `.tres` files |
| 2026-12-16 | `Hurtbox` raises a C# event, not a Godot signal | `HitData` is a struct and can't be a signal argument |
| 2026-12-16 | The player's weapon sweeps a shape query instead of toggling an `Area2D` | A fast strike would skip over targets between physics steps |
| 2026-12-16 | Placed objects are saved by node path, not a typed ID | Nothing to fill in; renaming or moving one makes it new |
| 2026-12-16 | A new enemy is a new `EnemyDef` on an inherited scene; new behavior is a new `EnemyState` | Keeps the shared enemy code unchanged |
