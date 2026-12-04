using Godot;

[GlobalClass]
public partial class ItemEntry : Resource
{
    [Export] public ItemDef Item { get; set; }
    [Export] public int Count { get; set; } = 1;
}