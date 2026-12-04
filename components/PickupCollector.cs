using Godot;

public partial class PickupCollector : Area2D
{
    [Export] private PlayerInventory _inventory;

    public override void _Ready() => AreaEntered += OnAreaEntered;

    private void OnAreaEntered(Area2D area)
    {
        if (area is not ItemPickup pickup || pickup.Stack == null) return;

        pickup.Stack = _inventory.TryPickup(pickup.Stack);
        if (pickup.Stack == null) pickup.QueueFree();
    }
}