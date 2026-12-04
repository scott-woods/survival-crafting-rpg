using Godot;

/// <summary>
/// Recipe definition for a craftable item
/// </summary>
[GlobalClass]
public partial class Recipe : Resource
{
    [Export] public string DisplayName { get; set; } = "";
    [Export] public Godot.Collections.Array<Ingredient> Ingredients { get; set; } = new();
    [Export] public ItemEntry Output { get; set; }

    [ExportGroup("Unlocking")]
    [Export] public bool KnownFromStart { get; set; }
    [Export] public ItemDef UnlockedByItem { get; set; }  // optional: learned on first pickup
    [Export] public string Station { get; set; }
}