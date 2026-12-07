using Godot;

/// <summary>
/// Component that handles what happens when an object in the environment is inspected
/// </summary>
[GlobalClass]
public partial class Inspectable : Node
{
    [Signal] public delegate void FinishedEventHandler();

    [Export] private Interactable _interactable;
    [Export] private Conversation _conversation;

    public override void _Ready() => _interactable.Interacted += _ => Inspect();

    public void Inspect() =>
        UIEvents.RequestConversation(_conversation, () => EmitSignal(SignalName.Finished));
}