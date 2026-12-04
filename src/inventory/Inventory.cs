using System;

public class Inventory
{
    private readonly ItemStack[] _slots;

    public event Action<int> SlotChanged;

    public Inventory(int size) => _slots = new ItemStack[size];

    public int Size => _slots.Length;
    public ItemStack this[int slot] => _slots[slot];

    public void Set(int slot, ItemStack stack)
    {
        _slots[slot] = stack;
        SlotChanged?.Invoke(slot);
    }

    // The core "click a slot" operation. `held` is what the mouse cursor is carrying.
    // Returns what the cursor is carrying afterward (null = empty hand).
    public ItemStack Exchange(int slot, ItemStack held)
    {
        ItemStack inSlot = _slots[slot];

        if (held == null && inSlot == null) return null;

        if (held == null)                       // pick up
        {
            _slots[slot] = null;
            SlotChanged?.Invoke(slot);
            return inSlot;
        }

        if (inSlot == null)                     // place
        {
            _slots[slot] = held;
            SlotChanged?.Invoke(slot);
            return null;
        }

        if (inSlot.Def == held.Def)             // merge same item
        {
            int moved = Math.Min(inSlot.SpaceLeft, held.Count);
            inSlot.Count += moved;
            held.Count -= moved;
            SlotChanged?.Invoke(slot);
            return held.Count > 0 ? held : null;
        }

        _slots[slot] = held;                    // swap different items
        SlotChanged?.Invoke(slot);
        return inSlot;
    }

    // Auto-insert for pickups and quick-move. Consumes from `stack`.
    // Returns the leftover that didn't fit, or null if everything did.
    public ItemStack Add(ItemStack stack)
    {
        for (int i = 0; i < _slots.Length && stack.Count > 0; i++)
        {
            ItemStack s = _slots[i];
            if (s == null || s.Def != stack.Def || s.SpaceLeft <= 0) continue;
            int moved = Math.Min(s.SpaceLeft, stack.Count);
            s.Count += moved;
            stack.Count -= moved;
            SlotChanged?.Invoke(i);
        }

        for (int i = 0; i < _slots.Length && stack.Count > 0; i++)
        {
            if (_slots[i] != null) continue;
            int moved = Math.Min(stack.Def.MaxStack, stack.Count);
            _slots[i] = new ItemStack(stack.Def, moved);
            stack.Count -= moved;
            SlotChanged?.Invoke(i);
        }

        return stack.Count > 0 ? stack : null;
    }
}