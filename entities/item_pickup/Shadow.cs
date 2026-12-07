using Godot;

public partial class Shadow : Node2D
{
    [Export] public float Radius { get; set; } = 3f;

    public override void _Draw() => DrawCircle(Vector2.Zero, Radius, new Color(0, 0, 0, 0.35f));
}