using System;
using Godot;

public partial class PlayerInventory : Node
{
    public const int HotbarSize = 10;
    public const int BackpackSize = 30;

    public Inventory Backpack { get; } = new(BackpackSize);
    public Inventory Hotbar { get; } = new(HotbarSize);
    public int SelectedSlot { get; private set; }

    public ItemDef SelectedItem => Hotbar[SelectedSlot]?.Def;

    public event Action<int> SelectedSlotChanged;     // for the HUD highlight
    public event Action<ItemDef> SelectedItemChanged; // for equipping

    public override void _Ready()
    {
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
}