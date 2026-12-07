using Godot;

[GlobalClass]
public partial class UiSounds : Resource
{
    [Export] public AudioStream HotbarSelect { get; set; }
    [Export] public AudioStream MenuOpen { get; set; }
    [Export] public AudioStream MenuClose { get; set; }
    [Export] public AudioStream ChestOpen { get; set; }
    [Export] public AudioStream ChestClose { get; set; }
    [Export] public AudioStream ItemPickUp { get; set; }   // lifting a stack out of a slot
    [Export] public AudioStream ItemPlace { get; set; }
    [Export] public AudioStream Craft { get; set; }
}