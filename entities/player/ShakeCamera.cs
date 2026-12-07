using Godot;

public partial class ShakeCamera : Camera2D
{
    [Export] private float _maxOffset = 4f;
    [Export] private float _decayPerSecond = 2.5f;

    private float _trauma;

    public override void _EnterTree() => Juice.CameraShakeRequested += AddTrauma;
    public override void _ExitTree() => Juice.CameraShakeRequested -= AddTrauma;

    private void AddTrauma(float amount) => _trauma = Mathf.Min(1f, _trauma + amount);

    public override void _Process(double delta)
    {
        if (_trauma <= 0f)
        {
            Offset = Vector2.Zero;
            return;
        }

        _trauma = Mathf.Max(0f, _trauma - _decayPerSecond * (float)delta);
        float strength = _trauma * _trauma;   // squared so small hits barely register
        var random = new Vector2(GD.Randf() * 2f - 1f, GD.Randf() * 2f - 1f);
        Offset = (random * _maxOffset * strength).Round();   // whole pixels keep it crisp
    }
}