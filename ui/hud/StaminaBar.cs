using Godot;

/// <summary>
/// Stamina readout. Fades out while full so it only clutters the screen when it matters,
/// and tints while the player is exhausted.
/// </summary>
public partial class StaminaBar : Control
{
    [Export] private ProgressBar _bar;
    [Export] private Color _normalTint = Colors.White;
    [Export] private Color _exhaustedTint = new(1f, 0.4f, 0.4f);
    [Export] private float _fadeDelay = 1f;
    [Export] private float _fadeSpeed = 4f;

    private Stamina _stamina;
    private float _idleTimer;

    public void Bind(Stamina stamina)
    {
        _stamina = stamina;
        _bar.MaxValue = stamina.Max;
        _bar.Value = stamina.Current;
        stamina.Changed += OnChanged;
        Modulate = Modulate with { A = 0f };
    }

    private void OnChanged(float current, float max)
    {
        _bar.MaxValue = max;
        _bar.Value = current;
        _idleTimer = 0f;
    }

    public override void _Process(double delta)
    {
        if (_stamina == null) return;

        float dt = (float)delta;
        bool full = _stamina.Current >= _stamina.Max;
        _idleTimer += dt;

        float target = full && _idleTimer > _fadeDelay ? 0f : 1f;
        Color tint = _stamina.Exhausted ? _exhaustedTint : _normalTint;
        Modulate = tint with { A = Mathf.MoveToward(Modulate.A, target, _fadeSpeed * dt) };
    }
}
