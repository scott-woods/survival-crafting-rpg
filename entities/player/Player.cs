using Godot;

public partial class Player : CharacterBody2D
{
    [Signal] public delegate void DiedEventHandler();
    /// <summary>The death fade is over and the scene is about to reload.</summary>
    [Signal] public delegate void RespawningEventHandler();

    [Export] public float MaxSpeed { get; set; } = 80f;
    [Export] public float Acceleration { get; set; } = 600f;
    [Export] public float Friction { get; set; } = 800f;

    [Export] private Sprite2D _sprite;
    [Export] private AnimationPlayer _animationPlayer;
    [Export] private Node2D _visuals;
    [Export] private HeldItem _heldItem;
    [Export] private PlayerInventory _inventory;
    [Export] private RecipeBook _recipeBook;

    [Export] private Stamina _stamina;
    [Export] private Health _health;
    [Export] private Hurtbox _hurtbox;

    [ExportGroup("Taking damage")]
    /// <summary>Seconds the player can't act after being hit; lets the knockback read.</summary>
    [Export] private float _hurtStunTime = 0.25f;
    /// <summary>Seconds of immunity after a hit, shown as a flicker.</summary>
    [Export] private float _invulnerableTime = 0.9f;
    [Export] private float _respawnDelay = 1.6f;
    [Export] private float _sprintStaminaPerSecond = 20f;

    [Export] private float _walkSpeed = 60f;
    [Export] private float _runSpeed = 100f;

    /// <summary>Movement speed multiplier; the held weapon lowers this while swinging.</summary>
    public float MoveScale { get; set; } = 1f;

    private bool _facingLocked;

    public Stamina Stamina => _stamina;
    public Health Health => _health;

    public bool IsDead => _health.IsDead;
    /// <summary>False while stunned or dead; gates movement input and attacking.</summary>
    public bool CanAct => !IsDead && _stunTimer <= 0f;

    private float _stunTimer;
    private float _invulnerableTimer;
    private Tween _flashTween;

    public Vector2 Facing { get; private set; } = Vector2.Down;

    public override void _Ready()
    {
        AddToGroup("player");   // how enemies find their target without a node path
        if (_sprite.Material != null)
            _sprite.Material = (Material)_sprite.Material.Duplicate();

        _hurtbox.HitReceived += OnHit;
        _health.Died += OnDied;

        _inventory.SelectedItemChanged += item => _heldItem.Equip(item as WeaponDef);
        _heldItem.Equip(_inventory.SelectedItem as WeaponDef);
    }
    
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        TickHurtTimers(dt);

        Vector2 input = CanAct ? Input.GetVector("left", "right", "up", "down") : Vector2.Zero;

        bool running = Input.IsActionPressed("run") && input != Vector2.Zero
                       && (_stamina == null || _stamina.CanSprint);
        if (running) _stamina?.Spend(_sprintStaminaPerSecond * dt);
        float speed = (running ? _runSpeed : _walkSpeed) * MoveScale;
        
        if (input != Vector2.Zero)
        {
            if (!_facingLocked) Facing = input;
            Velocity = Velocity.MoveToward(input * speed, Acceleration * dt);
        }
        else
        {
            Velocity = Velocity.MoveToward(Vector2.Zero, Friction * dt);
        }

        MoveAndSlide();
        if (!IsDead) UpdateAnimation(input, running);
    }

    private void TickHurtTimers(float dt)
    {
        _stunTimer = Mathf.Max(0f, _stunTimer - dt);
        if (_invulnerableTimer <= 0f || IsDead) return;

        _invulnerableTimer = Mathf.Max(0f, _invulnerableTimer - dt);
        // Flicker while immune; solid again the moment it ends.
        bool faded = _invulnerableTimer > 0f && Mathf.PosMod(_invulnerableTimer, 0.12f) < 0.06f;
        _visuals.Modulate = _visuals.Modulate with { A = faded ? 0.35f : 1f };
    }

    private void OnHit(HitData hit)
    {
        if (IsDead || _invulnerableTimer > 0f) return;

        _health.TakeDamage(hit.Damage);

        Juice.HitStop((IsDead ? 0.12f : 0.06f) * hit.Impact);
        Juice.ShakeCamera(Mathf.Min((IsDead ? 0.6f : 0.35f) * hit.Impact, 1f));

        Vector2 away = (GlobalPosition - hit.SourcePosition).Normalized();
        Velocity = away * hit.Knockback;
        _heldItem.Interrupt();
        _facingLocked = false;
        MoveScale = 1f;

        _stunTimer = _hurtStunTime;
        _invulnerableTimer = _invulnerableTime;

        _flashTween?.Kill();
        _flashTween = CreateTween();
        _flashTween.TweenMethod(Callable.From<float>(SetFlash), 1f, 0f, 0.15f);
    }

    private void SetFlash(float amount)
    {
        if (_sprite.Material is ShaderMaterial material)
            material.SetShaderParameter("flash", amount);
    }

    private void OnDied()
    {
        EmitSignal(SignalName.Died);
        _hurtbox.SetDeferred(Area2D.PropertyName.Monitorable, false);
        _visuals.Modulate = Colors.White;

        // Placeholder game over: fade out, then start over. Swap for a real death screen
        // and respawn/penalty rules once those are designed.
        var tween = CreateTween();
        tween.TweenProperty(_visuals, "modulate:a", 0f, _respawnDelay * 0.6f).SetDelay(_respawnDelay * 0.4f);
        tween.TweenCallback(Callable.From(() =>
        {
            EmitSignal(SignalName.Respawning);
            GetTree().ReloadCurrentScene();
        }));
    }

    /// <summary>Puts the player where a save left them.</summary>
    public void Restore(Vector2 position, Vector2 facing, int health)
    {
        GlobalPosition = position;
        ResetPhysicsInterpolation();   // otherwise it visibly slides there from the start point
        if (facing != Vector2.Zero) Facing = facing;
        _health.Restore(health);
    }

    /// <summary>One-off velocity kick, e.g. an attack lunge. Friction/acceleration bleed it off.</summary>
    public void Impulse(Vector2 velocity) => Velocity += velocity;

    /// <summary>Face a direction regardless of movement input, e.g. while swinging a weapon.</summary>
    public void LockFacing(Vector2 direction)
    {
        Facing = direction;
        _facingLocked = true;
    }

    public void UnlockFacing() => _facingLocked = false;

    private void UpdateAnimation(Vector2 input, bool running)
    {
        string state = "idle";
        if (input != Vector2.Zero)
        {
            state = "walk";
            if (running)
            {
                state = "run";
            }
        }
        string dir = GetDirectionName(Facing);

        if (dir == "side")
            _visuals.Scale = new Vector2(Facing.X < 0 ? -1 : 1, 1);

        string name = $"{state}_{dir}";
        if (_animationPlayer.CurrentAnimation != name)
            _animationPlayer.Play(name);
    }

    private static string GetDirectionName(Vector2 facing)
    {
        if (Mathf.Abs(facing.X) > Mathf.Abs(facing.Y))
            return "side";
        return facing.Y < 0 ? "up" : "down";
    }
}