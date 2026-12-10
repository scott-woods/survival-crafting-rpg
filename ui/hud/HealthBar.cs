using Godot;

/// <summary>Readout of a <see cref="Health"/> component.</summary>
public partial class HealthBar : Control
{
    [Export] private ProgressBar _bar;

    public void Bind(Health health)
    {
        _bar.MaxValue = health.MaxHealth;
        _bar.Value = health.Current;
        health.Changed += (current, max) =>
        {
            _bar.MaxValue = max;
            _bar.Value = current;
        };
    }
}
