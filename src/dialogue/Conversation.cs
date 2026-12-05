using Godot;

/// <summary>
/// Definition for a conversation
/// </summary>
[GlobalClass]
public partial class Conversation : Resource
{
    [Export] public Godot.Collections.Array<DialogueLine> Lines { get; set; } = new();
}