using Godot;

/// <summary>Hit stun: helpless while the knockback plays out, then back to the fight.</summary>
public partial class StaggerState : EnemyState
{
    private float _timer;

    public override void Enter() => _timer = Def.StaggerTime;

    public override void PhysicsUpdate(float dt)
    {
        Enemy.Decelerate(dt);
        _timer -= dt;
        if (_timer > 0f) return;

        if (Enemy.Target != null) Transition<ChaseState>();
        else Transition<IdleState>();
    }
}
