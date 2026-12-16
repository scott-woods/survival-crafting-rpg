using Godot;

[GlobalClass]
public partial class Health : Node
{
    [Signal] public delegate void ChangedEventHandler(int current, int max);
    [Signal] public delegate void DiedEventHandler();

    [Export] public int MaxHealth { get; set; } = 3;

    public int Current { get; private set; }
    public bool IsDead => Current <= 0;

    public override void _Ready() => Current = MaxHealth;

    /// <summary>Sets the maximum and refills; for data-driven owners that learn their max after _Ready.</summary>
    public void Initialize(int max)
    {
        MaxHealth = max;
        Current = max;
        EmitSignal(SignalName.Changed, Current, MaxHealth);
    }

    /// <summary>Sets current health, for loading a save.</summary>
    public void Restore(int current)
    {
        Current = Mathf.Clamp(current, 1, MaxHealth);
        EmitSignal(SignalName.Changed, Current, MaxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);
        EmitSignal(SignalName.Changed, Current, MaxHealth);
        if (IsDead) EmitSignal(SignalName.Died);
    }
}