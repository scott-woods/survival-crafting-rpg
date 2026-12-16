# 001: Save and load (single save)
Status: done

## What the player experiences
Quit whenever you like. Next launch, you're where you left off, with your things, and the world
remembers what you did. There is nothing to press.

## Rules and edge cases
**When it saves:** on closing the window, every 60 seconds (editable), and right after a crate
breaks, a recipe unlocks or the chest is closed. A crash or power cut loses at most the time since
the last save, and never leaves a broken or half-written save.

**What is restored**
- Player position, facing, health and selected hotbar slot.
- Hotbar and backpack, slot for slot. An item held on the cursor is saved onto a matching stack or
  into a free slot (backpack first), or dropped at the player's feet if there is no room.
- Discovered items and known recipes.
- Chest contents, slot for slot.
- Broken crates stay broken.
- Loose items on the ground stay where they lie, forever.

**What resets on load**
- Living and killed enemies: back at their spawn points at full health. Quitting mid-fight
  escapes the fight; that's accepted.
- Stamina (full), damaged but unbroken crates (full health), attacks, knockback, open menus and
  dialogue.

**Death (until 002):** you reappear at the start point with full health and keep everything. The
world stays as it was, and enemies reset. Quitting during the death fade loads as respawned.

**Changing content during development:** an old save still loads. Newly placed objects appear,
and saved things that no longer exist are skipped. A recipe added later is learned on load if the
item that unlocks it was already discovered. Chests and crates are recognised by their place in the
scene tree, so renaming or moving one there makes it new (moving it in the world does not).

**Unreadable save** (damaged, or from another save version): the file is renamed to
`save.bad-<date>-<time>.json`, a new game starts, and the error is logged.

**Starting over:** with the game closed, delete `save.json` from
`%APPDATA%\Godot\app_userdata\Survival Crafting Rpg\`.

## Done when
- [ ] Move, rearrange inventory, use the chest, quit, relaunch: all as you left it.
- [ ] A broken crate stays broken, and its uncollected loot is still there.
- [ ] A recipe unlocked before quitting is still in the crafting menu.
- [ ] A killed or chasing slime is back at its spawn after loading.
- [ ] Ending the process from Task Manager loses no more than about a minute.
- [ ] Dying keeps your items and does not bring crates back.
- [ ] Deleting the save file gives a fresh game.

## Out of scope
- Dropping items on death (002).
- Title screen, multiple save files (003). Each will be a completely separate game.
- Time, rooms, placed stations and storage, equipped gear, bags, quest and dialogue flags. Each
  feature's own spec adds what it saves.
- A "saving" indicator, manual save, quit button or pause menu.
