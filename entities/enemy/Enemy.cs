using Godot;

/// <summary>
/// Shared body of every enemy: health, getting hit, dying, movement helpers and target
/// lookup. What it actually does moment to moment lives in its <see cref="EnemyState"/>s.
/// </summary>
public partial class Enemy : CharacterBody2D
{
    [Export] public EnemyDef Def { get; set; }

    [Export] private EnemyStateMachine _machine;
    [Export] private Hurtbox _hurtbox;
    [Export] private Hitbox _hitbox;
    [Export] private Health _health;
    [Export] private Node2D _visual;
    [Export] private Sprite2D _sprite;
    [Export] private PackedScene _pickupScene;

    public EnemyStateMachine Machine => _machine;
    public Hitbox Hitbox => _hitbox;
    public Node2D Visual => _visual;
    public bool IsDead => _health.IsDead;

    /// <summary>Seconds until it may start another attack.</summary>
    public float AttackCooldownRemaining { get; set; }

    private Player _player;
    private Tween _hitTween;

    /// <summary>The player, or null if there isn't one to fight (absent or dead).</summary>
    public Player Target
    {
        get
        {
            if (!IsInstanceValid(_player))
                _player = GetTree().GetFirstNodeInGroup("player") as Player;
            return _player is { IsDead: false } ? _player : null;
        }
    }

    public override void _Ready()
    {
        if (_sprite.Material != null)
            _sprite.Material = (Material)_sprite.Material.Duplicate();   // per-enemy flash

        _health.Initialize(Def.MaxHealth);
        _hitbox.Damage = Def.AttackDamage;
        _hitbox.Knockback = Def.AttackKnockback;

        _hurtbox.HitReceived += OnHit;
        _health.Died += OnDied;
        _machine.Start(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        AttackCooldownRemaining = Mathf.Max(0f, AttackCooldownRemaining - dt);

        _machine.Update(dt);
        MoveAndSlide();
    }

    public float DistanceToTarget() =>
        Target is { } target ? GlobalPosition.DistanceTo(target.GlobalPosition) : float.PositiveInfinity;

    public Vector2 DirectionToTarget() =>
        Target is { } target ? GlobalPosition.DirectionTo(target.GlobalPosition) : Vector2.Zero;

    /// <summary>Accelerates toward moving in <paramref name="direction"/> at <paramref name="speed"/>.</summary>
    public void MoveInDirection(Vector2 direction, float speed, float dt)
    {
        Velocity = Velocity.MoveToward(direction * speed, Def.Acceleration * dt);
        Face(direction);
    }

    /// <summary>Plays one of this enemy's sounds positioned at it.</summary>
    public void PlaySound(AudioStream sound) => Audio.PlayAt(sound, GlobalPosition);

    public void Decelerate(float dt) => Velocity = Velocity.MoveToward(Vector2.Zero, Def.Friction * dt);

    /// <summary>Flips the visual to look toward a horizontal direction.</summary>
    public void Face(Vector2 direction)
    {
        if (Mathf.Abs(direction.X) > 0.1f)
            _visual.Scale = _visual.Scale with { X = Mathf.Abs(_visual.Scale.X) * Mathf.Sign(direction.X) };
    }

    private void OnHit(HitData hit)
    {
        if (IsDead) return;

        _health.TakeDamage(hit.Damage);

        Juice.HitStop((IsDead ? 0.08f : 0.04f) * hit.Impact);
        Juice.ShakeCamera(Mathf.Min((IsDead ? 0.35f : 0.15f) * hit.Impact, 1f));

        if (IsDead) return;   // Die() takes it from here

        PlaySound(Def.HurtSound);
        Vector2 away = (GlobalPosition - hit.SourcePosition).Normalized();
        Velocity = away * hit.Knockback * (1f - Def.KnockbackResistance);

        // Switch state before the flash: leaving a state (e.g. a telegraph) resets the flash.
        if (Def.StaggerTime > 0f) _machine.Transition<StaggerState>();
        PlayHitReaction(away);
    }

    private void PlayHitReaction(Vector2 away)
    {
        _hitTween?.Kill();
        _visual.Position = away * 3f;
        _hitTween = CreateTween().SetParallel();
        _hitTween.TweenProperty(_visual, "position", Vector2.Zero, 0.18f)
            .SetTrans(Tween.TransitionType.Elastic).SetEase(Tween.EaseType.Out);
        _hitTween.TweenMethod(Callable.From<float>(SetFlash), 1f, 0f, 0.12f);
    }

    /// <summary>0..1 whiteout of the sprite; also used for attack telegraphs.</summary>
    public void SetFlash(float amount)
    {
        if (_sprite.Material is ShaderMaterial material)
            material.SetShaderParameter("flash", amount);
    }

    // Died fires inside a physics callback, so removing collision objects is deferred.
    private void OnDied() => Callable.From(Die).CallDeferred();

    private void Die()
    {
        PlaySound(Def.DeathSound);
        _machine.Stop();
        _hitbox.Deactivate();
        _hurtbox.Monitorable = false;
        SetPhysicsProcess(false);

        var parent = GetParent<Node2D>();
        Loot.Drop(_pickupScene, Def.Drops, parent, parent.ToLocal(GlobalPosition));

        _hitTween?.Kill();
        SetFlash(1f);
        var tween = CreateTween().SetParallel();
        tween.TweenProperty(_visual, "scale", new Vector2(1.4f, 0.2f), 0.2f);
        tween.TweenProperty(_visual, "modulate:a", 0f, 0.2f);
        tween.Chain().TweenCallback(Callable.From(QueueFree));
    }
}
