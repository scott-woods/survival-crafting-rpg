using Godot;

public partial class ItemPickup : Area2D
{
    [Export] private Sprite2D _sprite;

    public ItemStack Stack { get; set; }

    public override void _Ready() => _sprite.Texture = Stack?.Def.Icon;
}