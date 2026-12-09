using Godot;

/// <summary>
/// Energy pool spent by sprinting and attacking. Refills after a short delay once nothing
/// has drawn from it. Emptying it completely locks sprinting until it recovers a bit.
/// </summary>
[GlobalClass]
public partial class Stamina : Node
{
    [Signal] public delegate void ChangedEventHandler(float current, float max);

    [Export] public float Max { get; set; } = 100f;
    [Export] public float RegenPerSecond { get; set; } = 35f;
    /// <summary>Seconds after the last spend before regeneration starts.</summary>
    [Export] public float RegenDelay { get; set; } = 0.8f;
    /// <summary>After hitting zero, sprinting stays locked until this much has regenerated.</summary>
    [Export] public float ExhaustionRecovery { get; set; } = 25f;

    public float Current { get; private set; }
    public bool Exhausted { get; private set; }
    public bool CanSprint => !Exhausted && Current > 0f;

    private float _regenTimer;

    public override void _Ready() => Current = Max;

    public bool Has(float amount) => Current >= amount;

    /// <summary>Spends stamina, clamping at zero. Always restarts the regen delay.</summary>
    public void Spend(float amount)
    {
        _regenTimer = RegenDelay;
        if (amount <= 0f) return;

        Current = Mathf.Max(0f, Current - amount);
        if (Current <= 0f) Exhausted = true;
        EmitSignal(SignalName.Changed, Current, Max);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (_regenTimer > 0f)
        {
            _regenTimer -= dt;
            return;
        }

        if (Current >= Max) return;

        Current = Mathf.Min(Max, Current + RegenPerSecond * dt);
        if (Exhausted && Current >= ExhaustionRecovery) Exhausted = false;
        EmitSignal(SignalName.Changed, Current, Max);
    }
}
