using System.Collections.Generic;
using Godot;

public partial class HeldItem : Node2D
{
    [Signal] public delegate void HitLandedEventHandler(Area2D target, WeaponDef weapon);

    [Export] private Node2D _pivot;
    [Export] private Sprite2D _sprite;
    [Export] private Area2D _hitbox;

    private const float InputBufferTime = 0.15f;

    private WeaponDef _weapon;
    private Player _player;
    private bool _swinging;
    private bool _finisher;
    private bool _attackHeld;
    private float _cooldown;
    private float _inputBuffer;
    private int _comboStep;
    private float _comboTimer;
    private int _swingDir = 1;
    private Tween _tween;
    private readonly HashSet<Area2D> _hitThisSwing = new();

    // The hitbox is swept in code instead of toggling an Area2D: the strike moves most of
    // its arc in a frame or two, so a physics-stepped Area2D would skip over targets.
    private bool _striking;
    private float _prevRotation;
    private Vector2 _prevPosition;
    private RectangleShape2D _hitShape;
    private PhysicsShapeQueryParameters2D _query;

    // Placeholder slash smear, drawn procedurally until there is real VFX art.
    private float _smearFrom, _smearTo, _smearAlpha;
    private bool _smearThrust;
    private Vector2 _smearDir, _smearStart;

    public override void _Ready()
    {
        _player = GetParent() as Player;
        _hitShape = new RectangleShape2D();
        _query = new PhysicsShapeQueryParameters2D
        {
            Shape = _hitShape,
            CollisionMask = _hitbox.CollisionMask,
            CollideWithAreas = true,
            CollideWithBodies = false,
        };
        _hitbox.Monitoring = false;   // unused at runtime; it only supplies the collision mask
    }

    public void Equip(WeaponDef weapon)
    {
        CancelSwing();
        _weapon = weapon;
        _comboStep = 0;
        _comboTimer = 0f;
        _cooldown = 0f;
        _pivot.Visible = weapon != null;
        if (weapon == null) return;

        _sprite.Texture = weapon.HeldTexture ?? weapon.Icon;
        _sprite.Position = new Vector2(weapon.HoldDistance, 0);
        _sprite.Centered = false;
        _sprite.Offset = -weapon.GripOffset;
        _sprite.RotationDegrees = weapon.ArtRotationDegrees;
        _hitShape.Size = weapon.HitboxSize;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("attack"))
        {
            _attackHeld = true;
            _inputBuffer = InputBufferTime;   // a press during recovery still counts
        }
        else if (@event.IsActionReleased("attack")) _attackHeld = false;
    }

    public override void _Process(double delta)
    {
        if (_weapon == null) return;

        float dt = (float)delta;
        _cooldown = Mathf.Max(0f, _cooldown - dt);
        _inputBuffer = Mathf.Max(0f, _inputBuffer - dt);
        if (!Input.IsActionPressed("attack")) _attackHeld = false;

        if (_striking) Sweep();
        if (_swinging) return;

        // Too slow to continue the combo: start over from the first swing.
        if (_comboTimer > 0f && (_comboTimer -= dt) <= 0f) _comboStep = 0;

        float aim = GetAimAngle();
        _pivot.Rotation = aim;
        _sprite.Scale = new Vector2(Mathf.Abs(aim) > Mathf.Pi / 2f ? -1f : 1f, 1f);

        if (_player is { CanAct: false }) return;

        if ((_attackHeld || _inputBuffer > 0f) && _cooldown <= 0f && CanAffordSwing()) StartSwing(aim);
    }

    public override void _Draw()
    {
        if (_smearAlpha <= 0.01f || _weapon == null) return;

        float inner = _weapon.HoldDistance + _weapon.HitboxSize.X * 0.35f;
        float outer = _weapon.HoldDistance + _weapon.HitboxSize.X;
        var color = new Color(1f, 1f, 1f, 0.6f * _smearAlpha);

        if (_smearThrust)
        {
            // A streak from where the blade started to where it is now.
            Vector2 perp = _smearDir.Orthogonal();
            Vector2 tail = _smearStart + _smearDir * inner;
            Vector2 tip = _pivot.Position + _smearDir * outer;
            DrawColoredPolygon(new[] { tail, tip + perp * 3f, tip + _smearDir * 3f, tip - perp * 3f }, color);
            return;
        }

        const int segments = 12;

        // A crescent that tapers toward its tail, trailing behind the blade.
        var points = new Vector2[(segments + 1) * 2];
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float angle = Mathf.Lerp(_smearFrom, _smearTo, t);
            float r = Mathf.Lerp(inner + (outer - inner) * 0.5f, outer, t);
            float thickness = (outer - inner) * 0.5f * t;
            points[i] = Vector2.FromAngle(angle) * (r + thickness * 0.5f);
            points[points.Length - 1 - i] = Vector2.FromAngle(angle) * (r - thickness * 0.5f);
        }

        DrawColoredPolygon(points, color);
    }

    private float NextSwingCost() =>
        _comboStep >= _weapon.ComboLength - 1 ? _weapon.FinisherStaminaCost : _weapon.StaminaCost;

    private bool CanAffordSwing() => _player?.Stamina == null || _player.Stamina.Has(NextSwingCost());

    private float GetAimAngle() => (GetGlobalMousePosition() - GlobalPosition).Angle();

    // A swing is windup (pull back, telegraphs) -> strike (very fast, hitbox live)
    // -> recovery (settle back to aim). The asymmetry between a slow pull-back and a
    // near-instant strike is most of what makes a swing feel snappy instead of floaty.
    // The combo finisher is a thrust: same phases, but the blade drives forward instead.
    private void StartSwing(float aim)
    {
        _inputBuffer = 0f;
        _swinging = true;
        _finisher = _comboStep >= _weapon.ComboLength - 1;
        _player?.Stamina?.Spend(NextSwingCost());
        _hitThisSwing.Clear();
        _swingDir = -_swingDir;

        float windup = _weapon.WindupDuration * (_finisher ? _weapon.FinisherWindupMultiplier : 1f);
        Vector2 dir = Vector2.FromAngle(aim);

        if (_player != null)
        {
            _player.MoveScale = _weapon.SwingMoveScale;
            _player.LockFacing(dir);
        }

        _tween = CreateTween();
        if (_finisher)
        {
            _pivot.Rotation = aim;
            _tween.TweenProperty(_pivot, "position", -dir * _weapon.ThrustPullBack, windup)
                  .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
            _tween.TweenCallback(Callable.From(() => BeginStrike(aim)));
            _tween.TweenProperty(_pivot, "position", dir * _weapon.ThrustDistance, _weapon.SwingDuration)
                  .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
        }
        else
        {
            float half = Mathf.DegToRad(_weapon.SwingArcDegrees) / 2f;
            float from = aim - half * _swingDir;
            float to = aim + half * _swingDir;
            float windupTo = from - Mathf.DegToRad(_weapon.WindupDegrees) * _swingDir;

            _tween.TweenProperty(_pivot, "rotation", windupTo, windup)
                  .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
            _tween.TweenCallback(Callable.From(() => BeginStrike(aim)));
            _tween.TweenProperty(_pivot, "rotation", to, _weapon.SwingDuration)
                  .SetTrans(Tween.TransitionType.Expo).SetEase(Tween.EaseType.Out);
        }

        _tween.TweenCallback(Callable.From(BeginRecovery));
        _tween.TweenMethod(Callable.From<float>(SettleToAim), 0f, 1f, _weapon.RecoveryDuration)
              .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.InOut);
        _tween.TweenCallback(Callable.From(EndSwing));
    }

    private float _settleFromRotation;
    private Vector2 _settleFromPosition;

    private void BeginStrike(float aim)
    {
        Audio.Play(_weapon.SwingSound);

        _prevRotation = _pivot.Rotation;
        _prevPosition = _pivot.Position;
        _striking = true;
        Sweep();

        float lunge = _weapon.LungeSpeed * (_finisher ? _weapon.FinisherLungeMultiplier : 1f);
        _player?.Impulse(Vector2.FromAngle(aim) * lunge);

        _smearThrust = _finisher;
        _smearDir = Vector2.FromAngle(aim);
        _smearStart = _pivot.Position;
        _smearFrom = _pivot.Rotation;
        _smearAlpha = 1f;
        var fade = CreateTween();
        fade.TweenMethod(Callable.From<float>(UpdateSmear), 0f, 1f, _weapon.SwingDuration + _weapon.RecoveryDuration * 0.6f);
    }

    // The smear's leading edge follows the blade, then the whole thing fades.
    private void UpdateSmear(float t)
    {
        _smearTo = _pivot.Rotation;
        _smearAlpha = 1f - t;
        QueueRedraw();
    }

    private void BeginRecovery()
    {
        Sweep();   // cover the final stretch of the strike
        _striking = false;
        _settleFromRotation = _pivot.Rotation;
        _settleFromPosition = _pivot.Position;
        if (_player != null) _player.MoveScale = _weapon.RecoveryMoveScale;
    }

    private void SettleToAim(float t)
    {
        _pivot.Rotation = Mathf.LerpAngle(_settleFromRotation, GetAimAngle(), t);
        _pivot.Position = _settleFromPosition.Lerp(Vector2.Zero, t);
    }

    private void EndSwing()
    {
        _swinging = false;
        _striking = false;
        _pivot.Position = Vector2.Zero;
        if (_player != null)
        {
            _player.MoveScale = 1f;
            _player.UnlockFacing();
        }
        if (_weapon == null) return;

        if (_finisher)
        {
            _comboStep = 0;
            _comboTimer = 0f;
            _cooldown = _weapon.Cooldown;
        }
        else
        {
            _comboStep++;
            _comboTimer = _weapon.ComboWindow;
        }
    }

    /// <summary>Aborts any swing in progress, e.g. when the wielder is hit.</summary>
    public void Interrupt()
    {
        _inputBuffer = 0f;
        _comboStep = 0;
        _comboTimer = 0f;
        CancelSwing();
    }

    private void CancelSwing()
    {
        _tween?.Kill();
        _smearAlpha = 0f;
        QueueRedraw();
        if (_swinging) EndSwing();
    }

    // Tests the hitbox at enough poses between last frame's and this frame's to leave no gaps.
    private void Sweep()
    {
        float rotation = _pivot.Rotation;
        Vector2 position = _pivot.Position;

        float angleSteps = Mathf.Abs(rotation - _prevRotation) / Mathf.DegToRad(8f);
        float moveSteps = position.DistanceTo(_prevPosition) / 6f;
        int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(angleSteps, moveSteps)));

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            TestHitboxAt(Mathf.Lerp(_prevRotation, rotation, t), _prevPosition.Lerp(position, t));
        }

        _prevRotation = rotation;
        _prevPosition = position;
    }

    private void TestHitboxAt(float rotation, Vector2 position)
    {
        var center = new Transform2D(0f, new Vector2(_weapon.HoldDistance + _weapon.HitboxSize.X / 2f, 0f));
        _query.Transform = GlobalTransform * new Transform2D(rotation, position) * center;

        foreach (var result in GetWorld2D().DirectSpaceState.IntersectShape(_query, 16))
            if (result["collider"].AsGodotObject() is Area2D area)
                HitArea(area);
    }

    private void HitArea(Area2D area)
    {
        if (_weapon == null || !_hitThisSwing.Add(area)) return;

        if (area is Hurtbox hurtbox)
        {
            int damage = _finisher ? Mathf.Max(1, Mathf.RoundToInt(_weapon.Damage * _weapon.FinisherDamageMultiplier)) : _weapon.Damage;
            float knockback = _weapon.Knockback * (_finisher ? _weapon.FinisherKnockbackMultiplier : 1f);
            float impact = _finisher ? _weapon.FinisherImpact : _weapon.Impact;
            hurtbox.ReceiveHit(new HitData(damage, knockback, GlobalPosition, impact));
        }

        EmitSignal(SignalName.HitLanded, area, _weapon);
    }
}
