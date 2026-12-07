using Godot;

[GlobalClass]
public partial class WeaponDef : ItemDef
{
    [Export] public int Damage { get; set; } = 1;
    [Export] public float Knockback { get; set; } = 100f;
    [Export] public float SwingDuration { get; set; } = 0.2f;
    [Export] public float Cooldown { get; set; } = 0.15f;
    [Export] public float SwingArcDegrees { get; set; } = 120f;
    [Export] public float HoldDistance { get; set; } = 14f;
    [Export] public Vector2 HitboxSize { get; set; } = new Vector2(16, 16);
    [Export] public Vector2 GripOffset { get; set; } = Vector2.Zero;
    [Export] public int ArtRotationDegrees { get; set; } = 0;
    [Export] public Texture2D HeldTexture { get; set; }
    [Export] public AudioStreamRandomizer SwingSound { get; set; }
}