using Godot;

/// <summary>
/// Component for anything that can be interacted with by the player
/// </summary>
[GlobalClass]
public partial class Interactable : Area2D
{
    [Signal] public delegate void InteractedEventHandler(Node2D interactor);

    [Export] public float InteractRange { get; set; } = 40f;

    public void Interact(Node2D interactor) =>
        EmitSignal(SignalName.Interacted, interactor);
}