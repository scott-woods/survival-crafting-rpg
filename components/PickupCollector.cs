using Godot;

public partial class PickupCollector : Area2D
{
    [Export] private PlayerInventory _inventory;
    [Export] private AudioStream _pickupSound;
    [Export] private float _pullSpeed = 140f;
    [Export] private float _collectDistance = 5f;

    public override void _PhysicsProcess(double delta)
    {
        foreach (Area2D area in GetOverlappingAreas())
        {
            if (area.GetParent() is not ItemPickup pickup || !pickup.CanBeCollected) continue;

            pickup.GlobalPosition =
                pickup.GlobalPosition.MoveToward(GlobalPosition, _pullSpeed * (float)delta);

            if (pickup.GlobalPosition.DistanceTo(GlobalPosition) <= _collectDistance)
                Collect(pickup);
        }
    }

    private void Collect(ItemPickup pickup)
    {
        ItemStack leftover = _inventory.TryPickup(pickup.Stack);
        if (leftover != null)
        {
            pickup.Stack = leftover;
            pickup.Delay(1f);   // inventory full: leave it alone for a second
            return;
        }

        Audio.Play(_pickupSound);
        pickup.QueueFree();
    }
}