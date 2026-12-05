using Godot;

/// <summary>
/// Data definition for who is speaking in dialogue
/// </summary>
[GlobalClass]
public partial class Character : Resource
{
    [Export] public string DisplayName { get; set; } = "";
    [Export] public Texture2D DefaultPortrait { get; set; }
}