using Godot;

public partial class Chest : StaticBody2D
{
    public const string Group = "chests";

    [Export] private Interactable _interactable;
    [Export] private int _slotCount = 12;
    [Export] private Godot.Collections.Array<ItemEntry> _contents = new();

    public Inventory Inventory { get; private set; }

    public override void _Ready()
    {
        AddToGroup(Group);
        Inventory = new Inventory(_slotCount);
        foreach (ItemEntry entry in _contents)
            if (entry?.Item != null)
                Inventory.Add(new ItemStack(entry.Item, entry.Count));

        _interactable.Interacted += _ => UIEvents.RequestOpenContainer(Inventory);
    }
}