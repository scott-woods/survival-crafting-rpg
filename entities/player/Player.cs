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

        if (input != Vector2.Zero)
        {
            Facing = input;
            Velocity = Velocity.MoveToward(input * MaxSpeed, Acceleration * dt);
        }
        else
        {
            Velocity = Velocity.MoveToward(Vector2.Zero, Friction * dt);
        }

        MoveAndSlide();
        UpdateAnimation(input);
    }

    private void UpdateAnimation(Vector2 input)
    {
        string state = input == Vector2.Zero ? "idle" : "walk";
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