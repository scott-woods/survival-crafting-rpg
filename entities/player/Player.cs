using Godot;

public partial class Player : CharacterBody2D
{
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
    [Export] private float _sprintStaminaPerSecond = 20f;

    [Export] private float _walkSpeed = 60f;
    [Export] private float _runSpeed = 100f;

    /// <summary>Movement speed multiplier; the held weapon lowers this while swinging.</summary>
    public float MoveScale { get; set; } = 1f;

    private bool _facingLocked;

    public Stamina Stamina => _stamina;

    public Vector2 Facing { get; private set; } = Vector2.Down;

    public override void _Ready()
    {
        _inventory.SelectedItemChanged += item => _heldItem.Equip(item as WeaponDef);
        _heldItem.Equip(_inventory.SelectedItem as WeaponDef);
    }
    
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector2 input = Input.GetVector("left", "right", "up", "down");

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
        UpdateAnimation(input, running);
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