using System;
using System.Collections.Generic;
using Godot;

/// <summary>
/// Holds an enemy's <see cref="EnemyState"/> children and switches between them. Add a state
/// to an enemy by adding a node; states are looked up by type.
/// </summary>
public partial class EnemyStateMachine : Node
{
    [Export] private EnemyState _initialState;

    private readonly Dictionary<Type, EnemyState> _states = new();

    public EnemyState Current { get; private set; }

    public void Start(Enemy enemy)
    {
        foreach (Node child in GetChildren())
        {
            if (child is not EnemyState state) continue;
            state.Bind(enemy);
            _states[state.GetType()] = state;
        }

        if (_initialState != null) Enter(_initialState);
    }

    public void Transition<T>() where T : EnemyState
    {
        if (_states.TryGetValue(typeof(T), out EnemyState next))
            Enter(next);
        else
            GD.PushWarning($"{GetParent().Name} has no {typeof(T).Name} to transition to.");
    }

    public void Update(float dt) => Current?.PhysicsUpdate(dt);

    /// <summary>Leaves the current state and runs none, e.g. on death.</summary>
    public void Stop()
    {
        Current?.Exit();
        Current = null;
    }

    private void Enter(EnemyState next)
    {
        Current?.Exit();
        Current = next;
        Current.Enter();
    }
}
