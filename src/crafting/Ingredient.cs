using Godot;

[GlobalClass]
public partial class Ingredient : Resource
{
    [Export] public ItemDef Item { get; set; }       // an exact item...
    [Export] public string Tag { get; set; } = "";   // ...or any item with this tag
    [Export] public int Count { get; set; } = 1;

    public bool Matches(ItemDef def) =>
        Item != null ? def == Item
            : !string.IsNullOrEmpty(Tag) && def.Tags.Contains(Tag);
}