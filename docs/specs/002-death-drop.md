# 002: Death drop
Status: draft (needs 001)

## What the player experiences
Die, and your hotbar and backpack stay where you fell. You reappear at the start point and can go
back for them.

## Rules and edge cases
- On death, everything in the hotbar, backpack and cursor goes into one bundle where you died.
- Interacting with the bundle opens it like a chest; you choose what to take.
- It stays until emptied, then disappears. It is saved.
- Dying again leaves a new bundle; older ones remain.
- You can only take from a bundle, not put items in.
- Dying with nothing leaves no bundle.
- Recipes and discovered items are kept. Equipped gear will be kept once it exists.
- You respawn at the start point with full health.

## Done when
- [ ] Die with items: you respawn empty-handed and the bundle is where you fell.
- [ ] Take some items, leave the rest, quit and load: the rest is still there.
- [ ] Die twice: both bundles exist.
- [ ] Emptying a bundle removes it.

## Out of scope
- XP loss, death screen, respawn points other than the start.

## Open questions
- The bundle needs a sprite; a placeholder goes in docs/asset-wishlist.md.
