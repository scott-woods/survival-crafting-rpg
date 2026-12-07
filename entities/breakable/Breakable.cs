using Godot;

public partial class Breakable : StaticBody2D
{
    [Export] private Hurtbox _hurtbox;
    [Export] private Health _health;
    [Export] private Node2D _visual;
    [Export] private PackedScene _pickupScene;
    [Export] private Godot.Collections.Array<ItemEntry> _drops = new();
    [Export] private AudioStreamRandomizer _hitSound;
    [Export] private AudioStreamRandomizer _breakSound;

    public override void _Ready()
    {
        _hurtbox.HitReceived += OnHit;
        _health.Died += OnDied;
    }

    private void OnHit(HitData hit)
    {
        _health.TakeDamage(hit.Damage);
        if (_health.IsDead) return;

        Audio.PlayAt(_hitSound, GlobalPosition);
        Shake();
    }

    private void Shake()
    {
        Tween tween = CreateTween();
        tween.TweenProperty(_visual, "position:x", 2f, 0.04f);
        tween.TweenProperty(_visual, "position:x", -2f, 0.04f);
        tween.TweenProperty(_visual, "position:x", 0f, 0.04f);
    }

    // Died fires during a physics callback, where adding collision objects isn't
    // allowed, so the actual breaking is deferred to the end of the frame.
    private void OnDied() => Callable.From(Break).CallDeferred();

    private void Break()
    {
        Audio.PlayAt(_breakSound, GlobalPosition);
        var parent = GetParent<Node2D>();
        Vector2 origin = parent.ToLocal(GlobalPosition);

        foreach (ItemEntry entry in _drops)
        {
            if (entry?.Item == null) continue;
            var pickup = _pickupScene.Instantiate<ItemPickup>();
            pickup.Stack = new ItemStack(entry.Item, entry.Count);
            pickup.Position = origin + new Vector2(GD.Randf() * 16f - 8f, GD.Randf() * 16f - 8f);
            parent.AddChild(pickup);
        }

        QueueFree();
    }
}