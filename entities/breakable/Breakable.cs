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
    [Export] private Sprite2D _sprite;
    [Export] private PackedScene _breakEffect;

    private Tween _recoilTween;
    private Tween _flashTween;

    public override void _Ready()
    {
        if (_sprite.Material != null)
            _sprite.Material = (Material)_sprite.Material.Duplicate();   // per-crate flash

        _hurtbox.HitReceived += OnHit;
        _health.Died += OnDied;
    }
    
    // Died fires during a physics callback, where adding collision objects isn't
    // allowed, so the actual breaking is deferred to the end of the frame.
    private void OnDied() => Callable.From(Break).CallDeferred();

    private void OnHit(HitData hit)
    {
        _health.TakeDamage(hit.Damage);

        Juice.HitStop((_health.IsDead ? 0.08f : 0.04f) * hit.Impact);
        Juice.ShakeCamera(Mathf.Min((_health.IsDead ? 0.35f : 0.15f) * hit.Impact, 1f));

        if (_health.IsDead) return;   // Break() takes it from here

        Audio.PlayAt(_hitSound, GlobalPosition);
        PlayHitReaction(hit);
    }

    private void PlayHitReaction(HitData hit)
    {
        Vector2 away = (GlobalPosition - hit.SourcePosition).Normalized();

        _recoilTween?.Kill();
        _visual.Position = away * 3f;
        _visual.Scale = new Vector2(1.15f, 0.85f);
        _recoilTween = CreateTween().SetParallel();
        _recoilTween.TweenProperty(_visual, "position", Vector2.Zero, 0.18f)
            .SetTrans(Tween.TransitionType.Elastic).SetEase(Tween.EaseType.Out);
        _recoilTween.TweenProperty(_visual, "scale", Vector2.One, 0.18f)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);

        _flashTween?.Kill();
        _flashTween = CreateTween();
        _flashTween.TweenMethod(Callable.From<float>(SetFlash), 1f, 0f, 0.12f);
    }

    private void SetFlash(float amount) =>
        ((ShaderMaterial)_sprite.Material).SetShaderParameter("flash", amount);

    private void Break()
    {
        var parent = GetParent<Node2D>();
        Vector2 origin = parent.ToLocal(GlobalPosition);

        Audio.PlayAt(_breakSound, GlobalPosition);

        if (_breakEffect != null)
        {
            var effect = _breakEffect.Instantiate<Node2D>();
            effect.Position = origin;
            parent.AddChild(effect);
        }

        foreach (ItemEntry entry in _drops)
        {
            if (entry?.Item == null) continue;
            for (int i = 0; i < entry.Count; i++)
                SpawnPickup(entry.Item, parent, origin);
        }

        QueueFree();
    }

    private void SpawnPickup(ItemDef item, Node2D parent, Vector2 origin)
    {
        var pickup = _pickupScene.Instantiate<ItemPickup>();
        pickup.Stack = new ItemStack(item, 1);
        pickup.Position = origin;
        parent.AddChild(pickup);

        float angle = GD.Randf() * Mathf.Tau;
        float speed = 25f + GD.Randf() * 30f;
        float lift = 110f + GD.Randf() * 40f;
        pickup.Launch(Vector2.FromAngle(angle) * speed, lift);
    }
}