using Godot;

/// <summary>Loiters: rests, drifts in a random direction, repeat. Notices the player in range.</summary>
public partial class IdleState : EnemyState
{
    [Export] private Vector2 _restTime = new(1f, 2.5f);
    [Export] private Vector2 _wanderTime = new(0.5f, 1.2f);

    private float _timer;
    private Vector2 _wanderDirection;

    public override void Enter() => StartRest();

    public override void PhysicsUpdate(float dt)
    {
        if (Enemy.DistanceToTarget() <= Def.AggroRange)
        {
            Transition<ChaseState>();
            return;
        }

        _timer -= dt;
        if (_wanderDirection == Vector2.Zero)
        {
            Enemy.Decelerate(dt);
            if (_timer <= 0f) StartWander();
        }
        else
        {
            Enemy.MoveInDirection(_wanderDirection, Def.WanderSpeed, dt);
            if (_timer <= 0f) StartRest();
        }
    }

    private void StartRest()
    {
        _wanderDirection = Vector2.Zero;
        _timer = (float)GD.RandRange(_restTime.X, _restTime.Y);
    }

    private void StartWander()
    {
        _wanderDirection = Vector2.FromAngle(GD.Randf() * Mathf.Tau);
        _timer = (float)GD.RandRange(_wanderTime.X, _wanderTime.Y);
    }
}
