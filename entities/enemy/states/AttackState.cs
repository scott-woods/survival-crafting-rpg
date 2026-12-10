using Godot;

/// <summary>
/// A melee lunge: telegraph (windup) -> strike (hitbox live, forward burst) -> recovery.
/// The windup is the player's chance to dodge; the recovery is their chance to punish.
/// </summary>
public partial class AttackState : EnemyState
{
    private enum Phase { Windup, Strike, Recovery }

    private Phase _phase;
    private float _timer;
    private Vector2 _direction;

    public override void Enter()
    {
        _phase = Phase.Windup;
        _timer = Def.AttackWindup;
        _direction = Enemy.DirectionToTarget();
        Enemy.Face(_direction);
        Enemy.PlaySound(Def.WindupSound);
    }

    public override void Exit()
    {
        // Also runs when a hit staggers it mid-attack.
        Enemy.Hitbox.Deactivate();
        Enemy.SetFlash(0f);
        Enemy.Visual.Scale = new Vector2(Mathf.Sign(Enemy.Visual.Scale.X), 1f);
        Enemy.AttackCooldownRemaining = Def.AttackCooldown;
    }

    public override void PhysicsUpdate(float dt)
    {
        _timer -= dt;

        switch (_phase)
        {
            case Phase.Windup:
                Enemy.Decelerate(dt);
                float progress = 1f - Mathf.Clamp(_timer / Def.AttackWindup, 0f, 1f);
                Enemy.SetFlash(progress * 0.6f);
                Enemy.Visual.Scale = new Vector2(Mathf.Sign(Enemy.Visual.Scale.X) * (1f + 0.15f * progress), 1f - 0.2f * progress);
                if (_timer <= 0f) BeginStrike();
                break;

            case Phase.Strike:
                if (_timer <= 0f) BeginRecovery();
                break;

            case Phase.Recovery:
                Enemy.Decelerate(dt);
                if (_timer <= 0f) Transition<ChaseState>();
                break;
        }
    }

    private void BeginStrike()
    {
        _phase = Phase.Strike;
        _timer = Def.AttackActive;
        Enemy.SetFlash(0f);
        Enemy.Visual.Scale = new Vector2(Mathf.Sign(Enemy.Visual.Scale.X), 1f);
        Enemy.Velocity = _direction * Def.AttackLunge;
        Enemy.Hitbox.Activate();
        Enemy.PlaySound(Def.AttackSound);
    }

    private void BeginRecovery()
    {
        _phase = Phase.Recovery;
        _timer = Def.AttackRecovery;
        Enemy.Hitbox.Deactivate();
    }
}
