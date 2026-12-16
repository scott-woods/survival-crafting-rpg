using Godot;

public partial class ItemPickup : CharacterBody2D
{
    public const string Group = "pickups";

    private const float Gravity = 450f;
    private const float Restitution = 0.45f;
    private const float BounceThreshold = 40f;
    private const int MaxBounces = 2;

    [Export] private Sprite2D _sprite;
    [Export] private Node2D _visual;
    [Export] private Node2D _shadow;
    [Export] private AudioStream _bounceSound;
    [Export] private float _pickupDelay = 0.5f;

    public ItemStack Stack { get; set; }
    public bool CanBeCollected => _delay <= 0f && !_airborne;

    private float _height;
    private float _verticalSpeed;
    private int _bounces;
    private float _delay;
    private bool _airborne;

    public override void _Ready()
    {
        AddToGroup(Group);
        _sprite.Texture = Stack?.Def.Icon;
        _delay = _pickupDelay;
    }

    public void Delay(float seconds) => _delay = seconds;

    public void Launch(Vector2 groundVelocity, float upwardSpeed)
    {
        Velocity = groundVelocity;
        _verticalSpeed = upwardSpeed;
        _height = 0.1f;
        _airborne = true;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (_delay > 0f) _delay -= dt;
        if (!_airborne) return;

        _verticalSpeed -= Gravity * dt;
        _height += _verticalSpeed * dt;

        if (_height <= 0f)
        {
            _height = 0f;
            if (_verticalSpeed < -BounceThreshold && _bounces < MaxBounces)
            {
                _verticalSpeed = -_verticalSpeed * Restitution;
                Velocity *= 0.6f;
                _bounces++;
                Audio.PlayAt(_bounceSound, GlobalPosition);
            }
            else
            {
                _airborne = false;
                Velocity = Vector2.Zero;
            }
        }

        KinematicCollision2D hit = MoveAndCollide(Velocity * dt);
        if (hit != null) Velocity = Velocity.Bounce(hit.GetNormal()) * 0.5f;

        _visual.Position = new Vector2(0f, -_height);
        _shadow.Scale = new Vector2(1f, 0.5f) * Mathf.Max(0.4f, 1f - _height / 40f);
    }
}