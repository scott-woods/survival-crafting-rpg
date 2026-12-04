using System;
using Godot;

public partial class SlotUI : Control
{
    [Export] private TextureRect _icon;
    [Export] private Label _count;
    [Export] private Control _highlight;
    [Export] private Control _background;

    public int Index { get; set; }
    public event Action<int, MouseButton> Clicked;

    public void SetStack(ItemStack stack)
    {
        _icon.Texture = stack?.Def.Icon;
        _count.Text = stack != null && stack.Count > 1 ? stack.Count.ToString() : "";
    }

    public void SetHighlighted(bool on) => _highlight.Visible = on;

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true } mb)
            Clicked?.Invoke(Index, mb.ButtonIndex);
    }
    
    public void ConfigureAsCursor()
    {
        TopLevel = true;
        Size = CustomMinimumSize;
        _background.Visible = false;
        IgnoreMouse(this);
    }

    private static void IgnoreMouse(Control control)
    {
        control.MouseFilter = MouseFilterEnum.Ignore;
        foreach (Node child in control.GetChildren())
            if (child is Control c) IgnoreMouse(c);
    }
}