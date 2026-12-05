using Godot;

/// <summary>
/// Component that allows the entity to interact with interactable objects
/// </summary>
public partial class Interactor : Node2D
{
    [Export(PropertyHint.Layers2DPhysics)] private uint _interactableMask = 1u << 3; // layer 4

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed("interact")) return;

        Interactable target = FindTargetUnderMouse();
        if (target == null) return;
        if (GlobalPosition.DistanceTo(target.GlobalPosition) > target.InteractRange) return;

        target.Interact(GetParent<Node2D>());
        GetViewport().SetInputAsHandled();
    }

    private Interactable FindTargetUnderMouse()
    {
        var query = new PhysicsPointQueryParameters2D
        {
            Position = GetGlobalMousePosition(),
            CollideWithAreas = true,
            CollideWithBodies = false,
            CollisionMask = _interactableMask,
        };

        foreach (var hit in GetWorld2D().DirectSpaceState.IntersectPoint(query, 8))
            if (hit["collider"].AsGodotObject() is Interactable interactable)
                return interactable;

        return null;
    }
}