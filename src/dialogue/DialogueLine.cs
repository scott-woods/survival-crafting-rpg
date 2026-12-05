using Godot;

/// <summary>
/// Definition for a line of dialogue
/// </summary>
[GlobalClass]
public partial class DialogueLine : Resource
{
    [Export] public Character Speaker { get; set; }           // null = narration / flavor text
    [Export] public Texture2D PortraitOverride { get; set; }  // e.g. a specific expression
    [Export(PropertyHint.MultilineText)] public string Text { get; set; } = "";
}