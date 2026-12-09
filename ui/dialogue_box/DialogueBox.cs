using System;
using Godot;

public partial class DialogueBox : Control
{
    [Export] private float _charsPerSecond = 40f;

    private TextureRect _portrait;
    private Label _speakerName;
    private RichTextLabel _text;
    private Control _continueMarker;

    private Conversation _conversation;
    private Action _onFinished;
    private int _index;
    private float _shown;
    private bool _lineComplete;

    public bool IsActive => Visible;

    public override void _Ready()
    {
        _portrait = GetNode<TextureRect>("%Portrait");
        _speakerName = GetNode<Label>("%SpeakerName");
        _text = GetNode<RichTextLabel>("%Text");
        _continueMarker = GetNode<Control>("%ContinueMarker");

        ProcessMode = ProcessModeEnum.Always;   // keeps running while the tree is paused

        // The tree is paused during dialogue, so this tween must ignore pausing.
        CreateTween().SetLoops().SetPauseMode(Tween.TweenPauseMode.Process)
            .TweenProperty(_continueMarker, "modulate:a", 0.25f, 0.45f)
            .From(1f).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        Visible = false;
    }

    public void Play(Conversation conversation, Action onFinished = null)
    {
        if (IsActive) return;
        if (conversation == null || conversation.Lines.Count == 0)
        {
            onFinished?.Invoke();
            return;
        }

        _conversation = conversation;
        _onFinished = onFinished;
        _index = 0;
        Visible = true;
        GetTree().Paused = true;
        ShowLine();
    }

    private void ShowLine()
    {
        DialogueLine line = _conversation.Lines[_index];
        Texture2D portrait = line.PortraitOverride ?? line.Speaker?.DefaultPortrait;

        _portrait.Texture = portrait;
        _portrait.Visible = portrait != null;
        _speakerName.Text = line.Speaker?.DisplayName ?? "";
        _speakerName.Visible = line.Speaker != null;

        _text.Text = line.Text;
        _text.VisibleCharacters = 0;
        _shown = 0f;
        _lineComplete = false;
        _continueMarker.Visible = false;
    }

    public override void _Process(double delta)
    {
        if (!Visible || _lineComplete) return;

        _shown += _charsPerSecond * (float)delta;
        _text.VisibleCharacters = (int)_shown;
        if (_shown >= _text.GetTotalCharacterCount()) CompleteLine();
    }

    private void CompleteLine()
    {
        _text.VisibleCharacters = -1;   // show everything
        _lineComplete = true;
        _continueMarker.Visible = true;
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible || !@event.IsActionPressed("dialogue_advance")) return;
        GetViewport().SetInputAsHandled();

        if (!_lineComplete)
        {
            CompleteLine();
            return;
        }

        _index++;
        if (_index >= _conversation.Lines.Count) Finish();
        else ShowLine();
    }

    private void Finish()
    {
        Visible = false;
        GetTree().Paused = false;

        Action done = _onFinished;
        _conversation = null;
        _onFinished = null;
        done?.Invoke();
    }
}