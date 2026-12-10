using Godot;

/// <summary>Closes in on the player in a straight line, attacking once in range.</summary>
public partial class ChaseState : EnemyState
{
    public override void PhysicsUpdate(float dt)
    {
        float distance = Enemy.DistanceToTarget();
        if (distance > Def.LoseInterestRange)
        {
            Transition<IdleState>();
            return;
        }

        if (distance <= Def.AttackRange && Enemy.AttackCooldownRemaining <= 0f)
        {
            Transition<AttackState>();
            return;
        }

        // Straight-line pursuit; swap for a NavigationAgent2D path once levels have obstacles.
        Enemy.MoveInDirection(Enemy.DirectionToTarget(), Def.ChaseSpeed, dt);
    }
}
