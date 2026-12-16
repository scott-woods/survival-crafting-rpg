using System;
using Godot;

public partial class Hud : CanvasLayer
{
    [Export] private PlayerInventory _playerInventory;
    [Export] private InventoryGrid _hotbarGrid;
    [Export] private InventoryGrid _backpackGrid;
    [Export] private Control _menu;
    [Export] private SlotUI _cursor;
    [Export] private Control _containerPanel;
    [Export] private InventoryGrid _containerGrid;
    [Export] private RecipeBook _recipeBook;
    [Export] private UiSounds _sounds;
    [Export] private Stamina _stamina;
    [Export] private Health _health;
    [Export] private HealthBar _healthBar;
    [Export] private StaminaBar _staminaBar;
    [Export] private Control _bottomHud;   // hotbar + stamina; hidden while talking

    private CraftingMenu _craftingMenu;
    private ItemStack _held;
    private DialogueBox _dialogueBox;

    public bool IsMenuOpen => _menu.Visible;
    /// <summary>What the mouse cursor is carrying, if anything.</summary>
    public ItemStack HeldStack => _held;
    public event Action ContainerClosed;

    public override void _Ready()
    {
        _hotbarGrid.Bind(_playerInventory.Hotbar);
        _backpackGrid.Bind(_playerInventory.Backpack);
        _hotbarGrid.Highlight(_playerInventory.SelectedSlot);
        _playerInventory.SelectedSlotChanged += _hotbarGrid.Highlight;

        _hotbarGrid.SlotClicked += OnSlotClicked;
        _backpackGrid.SlotClicked += OnSlotClicked;

        if (_staminaBar != null && _stamina != null) _staminaBar.Bind(_stamina);
        if (_healthBar != null && _health != null) _healthBar.Bind(_health);

        _cursor.ConfigureAsCursor();
        _cursor.Visible = false;
        _menu.Visible = false;
        
        _containerGrid.SlotClicked += OnSlotClicked;
        _containerPanel.Visible = false;
        UIEvents.ContainerRequested += OnContainerRequested;

        _craftingMenu = GetNode<CraftingMenu>("%CraftingMenu");
        _craftingMenu.Initialize(_playerInventory, _recipeBook);

        _dialogueBox = GetNode<DialogueBox>("%DialogueBox");
        UIEvents.ConversationRequested += OnConversationRequested;
        
        _playerInventory.SelectedSlotChanged += _ => Audio.Play(_sounds.HotbarSelect, Audio.UiBus);
        _craftingMenu.Opened += () => Audio.Play(_sounds.MenuOpen, Audio.UiBus);
        _craftingMenu.Closed += () => Audio.Play(_sounds.MenuClose, Audio.UiBus);
        _craftingMenu.Crafted += () => Audio.Play(_sounds.Craft, Audio.UiBus);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("inventory") && !_craftingMenu.IsOpen)
        {
            SetMenuOpen(!IsMenuOpen);
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("crafting") && !IsMenuOpen)
        {
            _craftingMenu.Toggle("none");
            GetViewport().SetInputAsHandled();
        }
        else if (IsMenuOpen && @event.IsActionPressed("ui_cancel"))
        {
            SetMenuOpen(false);
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Process(double delta)
    {
        if (_bottomHud != null) _bottomHud.Visible = !_dialogueBox.IsActive;

        if (_cursor.Visible)
            _cursor.GlobalPosition = _cursor.GetGlobalMousePosition() - _cursor.Size / 2f;
    }

    private void SetMenuOpen(bool open)
    {
        if (!open && !TryStowHeld()) return;

        bool wasContainer = _containerPanel.Visible;
        bool changed = _menu.Visible != open;
        _menu.Visible = open;

        if (!open)
        {
            _containerPanel.Visible = false;
            _containerGrid.Bind(null);
        }

        if (changed)
        {
            AudioStream sound = open ? _sounds.MenuOpen
                : wasContainer ? _sounds.ChestClose
                : _sounds.MenuClose;
            Audio.Play(sound, Audio.UiBus);
        }

        if (!open && wasContainer) ContainerClosed?.Invoke();
    }

    private bool TryStowHeld()
    {
        if (_held == null) return true;
        _held = _playerInventory.Backpack.Add(_held);
        if (_held != null) _held = _playerInventory.Hotbar.Add(_held);
        RefreshCursor();
        return _held == null;
    }


    private void OnSlotClicked(InventoryGrid grid, int index, MouseButton button)
    {
        if (!IsMenuOpen || button != MouseButton.Left) return;

        ItemStack before = _held;
        _held = grid.Inventory.Exchange(index, _held);

        if (before == null && _held != null) Audio.Play(_sounds.ItemPickUp, Audio.UiBus);
        else if (before != null) Audio.Play(_sounds.ItemPlace, Audio.UiBus);

        RefreshCursor();
    }

    private void RefreshCursor()
    {
        _cursor.SetStack(_held);
        _cursor.Visible = _held != null;
    }

    public override void _ExitTree()
    {
        UIEvents.ContainerRequested -= OnContainerRequested;
        UIEvents.ConversationRequested -= OnConversationRequested;
    }

    private void OnContainerRequested(Inventory inventory)
    {
        _containerGrid.Bind(inventory);
        _containerPanel.Visible = true;
        _menu.Visible = true;
        Audio.Play(_sounds.ChestOpen, Audio.UiBus);
    }
    
    private void OnConversationRequested(Conversation conversation, Action onFinished) =>
        _dialogueBox.Play(conversation, onFinished);
}