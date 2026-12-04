using Godot;

/// <summary>
/// Data definition for an item
/// </summary>
[GlobalClass]
public partial class ItemDef : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export] public Texture2D Icon { get; set; }
    [Export] public int MaxStack { get; set; } = 1;
    [Export] public Godot.Collections.Array<string> Tags { get; set; } = new();
}