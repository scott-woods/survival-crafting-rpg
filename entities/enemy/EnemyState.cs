using Godot;

/// <summary>
/// One behavior of an enemy (idle, chase, attack, ...), as a child node of its
/// <see cref="EnemyStateMachine"/>. Only the active state runs. States do not reference each
/// other's instances: they ask the machine to <see cref="Transition{T}"/> by type.
/// </summary>
public abstract partial class EnemyState : Node
{
    protected Enemy Enemy { get; private set; }
    protected EnemyDef Def => Enemy.Def;

    internal void Bind(Enemy enemy) => Enemy = enemy;

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void PhysicsUpdate(float dt) { }

    protected void Transition<T>() where T : EnemyState => Enemy.Machine.Transition<T>();
}
