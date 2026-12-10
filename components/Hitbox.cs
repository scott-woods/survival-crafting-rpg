using System.Collections.Generic;
using Godot;

/// <summary>
/// The attacking counterpart of <see cref="Hurtbox"/>: while active, delivers a hit to every
/// Hurtbox it overlaps (at most once per activation). Set its collision mask to the layer of
/// whatever it should be able to hurt. Off until <see cref="Activate"/> is called.
/// </summary>
[GlobalClass]
public partial class Hitbox : Area2D
{
    [Export] public int Damage { get; set; } = 1;
    [Export] public float Knockback { get; set; } = 120f;
    /// <summary>Scales hit-stop and camera shake, as <see cref="HitData.Impact"/>.</summary>
    [Export] public float Impact { get; set; } = 1f;

    private readonly HashSet<Hurtbox> _alreadyHit = new();
    private Node2D _source;

    public override void _Ready()
    {
        _source = Owner as Node2D ?? this;   // knockback pushes away from the owning entity
        Monitoring = false;
        AreaEntered += OnAreaEntered;
    }

    public void Activate()
    {
        _alreadyHit.Clear();
        // Deferred: this may be called from inside a physics callback. Overlaps that already
        // exist when monitoring turns on still raise AreaEntered on the next physics step.
        SetDeferred(Area2D.PropertyName.Monitoring, true);
    }

    public void Deactivate() => SetDeferred(Area2D.PropertyName.Monitoring, false);

    private void OnAreaEntered(Area2D area)
    {
        if (area is Hurtbox hurtbox && _alreadyHit.Add(hurtbox))
            hurtbox.ReceiveHit(new HitData(Damage, Knockback, _source.GlobalPosition, Impact));
    }
}
