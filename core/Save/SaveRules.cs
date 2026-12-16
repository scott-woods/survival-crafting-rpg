namespace Core.Save;

/// <summary>Adjustments made to a snapshot before it is written. The live game is not touched.</summary>
public static class SaveRules
{
    /// <summary>
    /// An item on the cursor goes into the inventory (backpack first, matching stacks before empty
    /// slots, the same as closing the menu). Whatever doesn't fit is left at the player's feet.
    /// </summary>
    public static void StowHeld(SaveData data, StackData? held, int maxStack)
    {
        if (held == null) return;

        int left = held.Count;
        left = AddTo(data.Backpack, held.Item, left, maxStack);
        left = AddTo(data.Hotbar, held.Item, left, maxStack);

        if (left > 0)
            data.LooseItems.Add(new LooseItemData(held.Item, left, data.Player.X, data.Player.Y));
    }

    /// <summary>A dead player is saved as already respawned.</summary>
    public static void RespawnIfDead(SaveData data)
    {
        if (data.Player.Health > 0) return;
        data.Player.AtStart = true;
    }

    private static int AddTo(List<StackData?> slots, string item, int count, int maxStack)
    {
        for (int i = 0; i < slots.Count && count > 0; i++)
        {
            if (slots[i] is not { } stack || stack.Item != item) continue;
            int moved = Math.Clamp(maxStack - stack.Count, 0, count);
            slots[i] = stack with { Count = stack.Count + moved };
            count -= moved;
        }

        for (int i = 0; i < slots.Count && count > 0; i++)
        {
            if (slots[i] != null) continue;
            int moved = Math.Min(maxStack, count);
            slots[i] = new StackData(item, moved);
            count -= moved;
        }

        return count;
    }
}
