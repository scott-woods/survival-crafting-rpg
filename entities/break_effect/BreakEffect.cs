using Godot;

public partial class BreakEffect : CpuParticles2D
{
    public override void _Ready()
    {
        Finished += QueueFree;
        Emitting = true;
    }
}