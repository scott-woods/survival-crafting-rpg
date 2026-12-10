using Godot;

/// <summary>
/// Everything that distinguishes one enemy type's stats and behavior tuning from another.
/// Author instances as .tres in data/enemies/. A new enemy that behaves like an existing one
/// is just a new EnemyDef on an inherited enemy scene; genuinely new behavior is a new
/// <see cref="EnemyState"/>.
/// </summary>
[GlobalClass]
public partial class EnemyDef : Resource
{
    [Export] public string DisplayName { get; set; } = "Enemy";
    [Export] public int MaxHealth { get; set; } = 3;

    [ExportGroup("Movement")]
    [Export] public float WanderSpeed { get; set; } = 18f;
    [Export] public float ChaseSpeed { get; set; } = 45f;
    [Export] public float Acceleration { get; set; } = 400f;
    /// <summary>How quickly knockback and lunges bleed off.</summary>
    [Export] public float Friction { get; set; } = 500f;

    [ExportGroup("Senses")]
    /// <summary>Starts chasing the player inside this distance (px).</summary>
    [Export] public float AggroRange { get; set; } = 90f;
    /// <summary>Gives up the chase beyond this distance (px). Keep above AggroRange so it doesn't flicker.</summary>
    [Export] public float LoseInterestRange { get; set; } = 150f;

    [ExportGroup("Attack")]
    /// <summary>Starts an attack when the player is this close (px).</summary>
    [Export] public float AttackRange { get; set; } = 22f;
    [Export] public int AttackDamage { get; set; } = 1;
    [Export] public float AttackKnockback { get; set; } = 140f;
    /// <summary>Telegraph before the attack lands. This is the player's window to react.</summary>
    [Export] public float AttackWindup { get; set; } = 0.4f;
    /// <summary>How long the attack's hitbox is live.</summary>
    [Export] public float AttackActive { get; set; } = 0.18f;
    [Export] public float AttackRecovery { get; set; } = 0.45f;
    /// <summary>Extra wait after recovery before it may attack again.</summary>
    [Export] public float AttackCooldown { get; set; } = 0.6f;
    /// <summary>Forward burst when the attack starts (px/s).</summary>
    [Export] public float AttackLunge { get; set; } = 110f;

    [ExportGroup("Defense")]
    /// <summary>How long a hit staggers it, cancelling whatever it was doing. 0 = never interrupted.</summary>
    [Export] public float StaggerTime { get; set; } = 0.3f;
    /// <summary>0 takes full knockback, 1 takes none.</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float KnockbackResistance { get; set; }

    [ExportGroup("Sounds")]
    /// <summary>Played as the attack telegraph begins.</summary>
    [Export] public AudioStreamRandomizer WindupSound { get; set; }
    /// <summary>Played when the strike itself lands.</summary>
    [Export] public AudioStreamRandomizer AttackSound { get; set; }
    [Export] public AudioStreamRandomizer HurtSound { get; set; }
    [Export] public AudioStreamRandomizer DeathSound { get; set; }

    [ExportGroup("Loot")]
    [Export] public Godot.Collections.Array<ItemEntry> Drops { get; set; } = new();
}
