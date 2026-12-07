using Godot;

public partial class PickupCollector : Area2D
{
    [Export] private PlayerInventory _inventory;
    [Export] private AudioStreamRandomizer _pickupSound;

    public override void _Ready() => AreaEntered += OnAreaEntered;

    private void OnAreaEntered(Area2D area)
    {
        if (area is not ItemPickup pickup || pickup.Stack == null) return;

        int before = pickup.Stack.Count;
        ItemStack leftover = _inventory.TryPickup(pickup.Stack);
        bool collectedAny = leftover == null || leftover.Count < before;

        pickup.Stack = leftover;
        if (collectedAny) Audio.Play(_pickupSound);
        if (leftover == null) pickup.QueueFree();
    }
}