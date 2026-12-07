using Godot;

public partial class Audio : Node
{
    public const string SfxBus = "SFX";
    public const string UiBus = "UI";

    private static Audio _instance;

    public override void _Ready()
    {
        _instance = this;
        ProcessMode = ProcessModeEnum.Always;   // sounds keep working while dialogue pauses the tree
    }

    public static void Play(AudioStream stream, string bus = SfxBus, float volumeDb = 0f)
    {
        if (stream == null || _instance == null) return;

        var player = new AudioStreamPlayer { Stream = stream, Bus = bus, VolumeDb = volumeDb };
        _instance.AddChild(player);
        player.Finished += player.QueueFree;
        player.Play();
    }

    public static void PlayAt(AudioStream stream, Vector2 position, string bus = SfxBus, float volumeDb = 0f)
    {
        if (stream == null || _instance == null) return;

        var player = new AudioStreamPlayer2D { Stream = stream, Bus = bus, VolumeDb = volumeDb };
        _instance.AddChild(player);
        player.GlobalPosition = position;   // set after AddChild: it needs to be in the tree
        player.Finished += player.QueueFree;
        player.Play();
    }
}