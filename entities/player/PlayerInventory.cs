using System;
using System.Collections.Generic;
using Godot;

public partial class PlayerInventory : Node
{
    private readonly HashSet<ItemDef> _discovered = new();
    private Inventory[] _all;
    
    public const int HotbarSize = 10;
    public const int BackpackSize = 30;

    public Inventory Backpack { get; } = new(BackpackSize);
    public Inventory Hotbar { get; } = new(HotbarSize);
    public int SelectedSlot { get; private set; }

    public ItemDef SelectedItem => Hotbar[SelectedSlot]?.Def;
    public IReadOnlyList<Inventory> All => _all ??= new[] { Hotbar, Backpack };
    public IReadOnlyCollection<ItemDef> Discovered => _discovered;

    public event Action<int> SelectedSlotChanged;     // for the HUD highlight
    public event Action<ItemDef> SelectedItemChanged; // for equipping
    public event Action<ItemDef> ItemDiscovered;

    public override void _Ready()
    {
        Backpack.SlotChanged += slot => CheckDiscovery(Backpack[slot]);
        Hotbar.SlotChanged += slot => CheckDiscovery(Hotbar[slot]);
        
        // The held item also changes if the selected slot's contents change.
        Hotbar.SlotChanged += slot =>
        {
            if (slot == SelectedSlot) SelectedItemChanged?.Invoke(SelectedItem);
        };
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            int slot = KeyToSlot(key.Keycode);
            if (slot >= 0) Select(slot);
        }
        else if (@event.IsActionPressed("hotbar_next"))
            Select((SelectedSlot + 1) % HotbarSize);
        else if (@event.IsActionPressed("hotbar_prev"))
            Select((SelectedSlot + HotbarSize - 1) % HotbarSize);
    }

    public void Select(int slot)
    {
        if (slot == SelectedSlot) return;
        SelectedSlot = slot;
        SelectedSlotChanged?.Invoke(slot);
        SelectedItemChanged?.Invoke(SelectedItem);
    }
    
    /// <summary>Marks items as already discovered without announcing them, for loading a save.</summary>
    public void RestoreDiscovered(IEnumerable<ItemDef> items) => _discovered.UnionWith(items);

    public ItemStack TryPickup(ItemStack stack)
    {
        stack = Hotbar.Add(stack);
        return stack == null ? null : Backpack.Add(stack);
    }

    private static int KeyToSlot(Key k) => k switch
    {
        >= Key.Key1 and <= Key.Key9 => (int)(k - Key.Key1),
        Key.Key0 => 9,
        _ => -1,
    };

    private void CheckDiscovery(ItemStack stack)
    {
        if (stack != null && _discovered.Add(stack.Def))
            ItemDiscovered?.Invoke(stack.Def);
    }
}