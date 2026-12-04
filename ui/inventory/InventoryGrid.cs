using System;
using System.Collections.Generic;
using Godot;

public partial class InventoryGrid : GridContainer
{
    [Export] private PackedScene _slotScene;

    private readonly List<SlotUI> _slots = new();
    private Inventory _inventory;

    public Inventory Inventory => _inventory;
    public event Action<InventoryGrid, int, MouseButton> SlotClicked;

    public void Bind(Inventory inventory)
    {
        if (_inventory != null) _inventory.SlotChanged -= Refresh;
        foreach (SlotUI s in _slots) s.QueueFree();
        _slots.Clear();

        _inventory = inventory;
        if (inventory == null) return;

        for (int i = 0; i < inventory.Size; i++)
        {
            var slot = _slotScene.Instantiate<SlotUI>();
            slot.Index = i;
            slot.Clicked += (index, button) => SlotClicked?.Invoke(this, index, button);
            AddChild(slot);
            slot.SetStack(inventory[i]);
            _slots.Add(slot);
        }
        inventory.SlotChanged += Refresh;
    }

    public void Highlight(int index)
    {
        for (int i = 0; i < _slots.Count; i++)
            _slots[i].SetHighlighted(i == index);
    }

    private void Refresh(int index) => _slots[index].SetStack(_inventory[index]);

    public override void _ExitTree()
    {
        if (_inventory != null) _inventory.SlotChanged -= Refresh;
    }
}