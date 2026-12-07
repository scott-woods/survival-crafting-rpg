using System.Collections.Generic;
using Godot;

public partial class HeldItem : Node2D
{
    [Signal] public delegate void HitLandedEventHandler(Area2D target, WeaponDef weapon);

    [Export] private Node2D _pivot;
    [Export] private Sprite2D _sprite;
    [Export] private Area2D _hitbox;
    [Export] private CollisionShape2D _hitboxShape;

    private WeaponDef _weapon;
    private bool _swinging;
    private bool _attackHeld;
    private float _cooldown;
    private int _swingDir = 1;
    private Tween _tween;
    private readonly HashSet<Area2D> _hitThisSwing = new();

    public override void _Ready()
    {
        _hitbox.AreaEntered += OnHitboxAreaEntered;
        SetHitboxActive(false);
    }

    public void Equip(WeaponDef weapon)
    {
        CancelSwing();
        _weapon = weapon;
        _pivot.Visible = weapon != null;
        if (weapon == null) return;

        _sprite.Texture = weapon.HeldTexture ?? weapon.Icon;
        _sprite.Position = new Vector2(weapon.HoldDistance, 0);
        _sprite.Centered = false;
        _sprite.Offset = -weapon.GripOffset;;
        _sprite.RotationDegrees = weapon.ArtRotationDegrees;
        _hitbox.Position = new Vector2(weapon.HoldDistance + weapon.HitboxSize.X / 2f, 0);
        _hitboxShape.Shape = new RectangleShape2D { Size = weapon.HitboxSize };
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("attack")) _attackHeld = true;
        else if (@event.IsActionReleased("attack")) _attackHeld = false;
    }

    public override void _Process(double delta)
    {
        if (_weapon == null) return;

        _cooldown = Mathf.Max(0f, _cooldown - (float)delta);
        if (!Input.IsActionPressed("attack")) _attackHeld = false;
        if (_swinging) return;

        float aim = GetAimAngle();
        _pivot.Rotation = aim;
        _sprite.Scale = new Vector2(Mathf.Abs(aim) > Mathf.Pi / 2f ? -1f : 1f, 1f);

        if (_attackHeld && _cooldown <= 0f) StartSwing(aim);
    }

    private float GetAimAngle() => (GetGlobalMousePosition() - GlobalPosition).Angle();

    private void StartSwing(float aim)
    {
        Audio.Play(_weapon.SwingSound);
        _swinging = true;
        _hitThisSwing.Clear();
        _swingDir = -_swingDir;

        float half = Mathf.DegToRad(_weapon.SwingArcDegrees) / 2f;
        _pivot.Rotation = aim - half * _swingDir;
        SetHitboxActive(true);

        _tween = CreateTween();
        _tween.TweenProperty(_pivot, "rotation", aim + half * _swingDir, _weapon.SwingDuration)
              .SetTrans(Tween.TransitionType.Quad)
              .SetEase(Tween.EaseType.Out);
        _tween.TweenCallback(Callable.From(EndSwing));
    }

    private void EndSwing()
    {
        _swinging = false;
        SetHitboxActive(false);
        _cooldown = _weapon?.Cooldown ?? 0f;
    }

    private void CancelSwing()
    {
        _tween?.Kill();
        if (_swinging) EndSwing();
    }

    private void SetHitboxActive(bool active) =>
        _hitboxShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, !active);

    private void OnHitboxAreaEntered(Area2D area)
    {
        if (_weapon == null || !_hitThisSwing.Add(area)) return;

        if (area is Hurtbox hurtbox)
            hurtbox.ReceiveHit(new HitData(_weapon.Damage, _weapon.Knockback, GlobalPosition));

        EmitSignal(SignalName.HitLanded, area, _weapon);
    }
}