using Godot;

[GlobalClass]
public partial class WeaponDef : ItemDef
{
    [ExportGroup("Damage")]
    [Export] public int Damage { get; set; } = 1;
    [Export] public float Knockback { get; set; } = 100f;

    [ExportGroup("Swing timing")]
    /// <summary>Pull-back before the strike. The telegraph; also what makes the strike feel fast.</summary>
    [Export] public float WindupDuration { get; set; } = 0.09f;
    /// <summary>The fast part. The hitbox is live only during this.</summary>
    [Export] public float SwingDuration { get; set; } = 0.09f;
    /// <summary>Vulnerable follow-through. Doubles as the gap between combo hits.</summary>
    [Export] public float RecoveryDuration { get; set; } = 0.14f;
    /// <summary>Extra lockout after the finisher, so the combo can't be chained forever.</summary>
    [Export] public float Cooldown { get; set; } = 0.3f;

    [ExportGroup("Swing shape")]
    [Export] public float SwingArcDegrees { get; set; } = 140f;
    [Export] public float WindupDegrees { get; set; } = 25f;

    [ExportGroup("Combo")]
    [Export] public int ComboLength { get; set; } = 3;
    /// <summary>How long after a swing ends the next press still continues the combo.</summary>
    [Export] public float ComboWindow { get; set; } = 0.3f;
    [Export] public float FinisherDamageMultiplier { get; set; } = 2f;
    [Export] public float FinisherKnockbackMultiplier { get; set; } = 1.8f;
    /// <summary>The finisher is a thrust: how far the blade drives forward (px).</summary>
    [Export] public float ThrustDistance { get; set; } = 20f;
    /// <summary>How far the blade draws back before the thrust (px).</summary>
    [Export] public float ThrustPullBack { get; set; } = 6f;
    [Export] public float FinisherWindupMultiplier { get; set; } = 1.4f;

    [ExportGroup("Commitment")]
    /// <summary>Forward burst when the strike starts (px/s).</summary>
    [Export] public float LungeSpeed { get; set; } = 90f;
    [Export] public float FinisherLungeMultiplier { get; set; } = 1.6f;
    /// <summary>Movement speed multiplier during windup and strike.</summary>
    [Export] public float SwingMoveScale { get; set; } = 0.3f;
    /// <summary>Movement speed multiplier during recovery.</summary>
    [Export] public float RecoveryMoveScale { get; set; } = 0.7f;

    [ExportGroup("Stamina")]
    /// <summary>A swing can only start if the player has at least this much.</summary>
    [Export] public float StaminaCost { get; set; } = 12f;
    [Export] public float FinisherStaminaCost { get; set; } = 20f;

    [ExportGroup("Impact")]
    /// <summary>Scales hit-stop and camera shake on whatever gets hit.</summary>
    [Export] public float Impact { get; set; } = 1f;
    [Export] public float FinisherImpact { get; set; } = 1.8f;

    [ExportGroup("Held item")]
    [Export] public float HoldDistance { get; set; } = 14f;
    [Export] public Vector2 HitboxSize { get; set; } = new Vector2(16, 16);
    [Export] public Vector2 GripOffset { get; set; } = Vector2.Zero;
    [Export] public int ArtRotationDegrees { get; set; } = 0;
    [Export] public Texture2D HeldTexture { get; set; }
    [Export] public AudioStreamRandomizer SwingSound { get; set; }
}
