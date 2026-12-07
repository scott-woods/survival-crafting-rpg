using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class CraftingMenu : Control
{
    [Export] private PackedScene _ingredientRowScene;

    private VBoxContainer _recipeList, _ingredientRows, _detail;
    private Label _emptyLabel, _recipeName, _outputLabel, _quantityLabel;
    private TextureRect _outputIcon;
    private Button _minusButton, _plusButton, _maxButton, _craftButton;

    private PlayerInventory _inventory;
    private RecipeBook _recipes;
    private string _station = "";
    private Recipe _selected;
    private int _quantity = 1;
    private bool _dirty;

    private readonly ButtonGroup _group = new();
    private readonly Dictionary<Recipe, Button> _buttons = new();

    public bool IsOpen => Visible;
    
    public event Action Opened;
    public event Action Closed;
    public event Action Crafted;

    public override void _Ready()
    {
        _recipeList = GetNode<VBoxContainer>("%RecipeList");
        _ingredientRows = GetNode<VBoxContainer>("%IngredientRows");
        _detail = GetNode<VBoxContainer>("%Detail");
        _emptyLabel = GetNode<Label>("%EmptyLabel");
        _recipeName = GetNode<Label>("%RecipeName");
        _outputLabel = GetNode<Label>("%OutputLabel");
        _quantityLabel = GetNode<Label>("%QuantityLabel");
        _outputIcon = GetNode<TextureRect>("%OutputIcon");
        _minusButton = GetNode<Button>("%MinusButton");
        _plusButton = GetNode<Button>("%PlusButton");
        _maxButton = GetNode<Button>("%MaxButton");
        _craftButton = GetNode<Button>("%CraftButton");

        _minusButton.Pressed += () => SetQuantity(_quantity - 1);
        _plusButton.Pressed += () => SetQuantity(_quantity + 1);
        _maxButton.Pressed += () => SetQuantity(int.MaxValue);   // clamped in Refresh
        _craftButton.Pressed += OnCraftPressed;

        Visible = false;
    }

    public void Initialize(PlayerInventory inventory, RecipeBook recipes)
    {
        _inventory = inventory;
        _recipes = recipes;
        _recipes.Unlocked += _ => { if (Visible) RebuildList(); };
    }

    public void Toggle(string station = "")
    {
        if (Visible) Close(); else Open(station);
    }

    public void Open(string station = "")
    {
        _station = station;
        foreach (Inventory inv in _inventory.All) inv.SlotChanged += OnSlotChanged;
        RebuildList();
        Visible = true;
        Opened?.Invoke();
    }

    public void Close()
    {
        foreach (Inventory inv in _inventory.All) inv.SlotChanged -= OnSlotChanged;
        Visible = false;
        Closed?.Invoke();
    }

    public override void _ExitTree()
    {
        if (_inventory == null) return;
        foreach (Inventory inv in _inventory.All) inv.SlotChanged -= OnSlotChanged;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("ui_cancel"))
        {
            Close();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Process(double delta)
    {
        if (Visible && _dirty) Refresh();
    }

    private void OnSlotChanged(int _) => _dirty = true;

    private void RebuildList()
    {
        ClearChildren(_recipeList);
        _buttons.Clear();

        List<Recipe> recipes = _recipes.Known
            .Where(r => r.Station == _station)
            .OrderBy(r => r.DisplayName)
            .ToList();

        _emptyLabel.Visible = recipes.Count == 0;

        foreach (Recipe recipe in recipes)
        {
            var button = new Button
            {
                Text = recipe.DisplayName,
                Icon = recipe.Output?.Item?.Icon,
                Alignment = HorizontalAlignment.Left,
                ToggleMode = true,
                ButtonGroup = _group,
                FocusMode = FocusModeEnum.None,
            };
            button.Pressed += () => Select(recipe);
            _recipeList.AddChild(button);
            _buttons[recipe] = button;
        }

        Select(recipes.Contains(_selected) ? _selected : recipes.FirstOrDefault());
    }

    private void Select(Recipe recipe)
    {
        _selected = recipe;
        _quantity = 1;
        if (recipe != null && _buttons.TryGetValue(recipe, out Button button))
            button.ButtonPressed = true;
        Refresh();
    }

    private void SetQuantity(int quantity)
    {
        _quantity = quantity;
        Refresh();
    }

    private void Refresh()
    {
        _dirty = false;

        // Dim recipes you can't currently make, but keep them selectable.
        foreach (var (recipe, button) in _buttons)
        {
            bool craftable = Crafting.MaxCraftable(recipe, _inventory.All, _inventory.All) > 0;
            button.Modulate = craftable ? Colors.White : new Color(1f, 1f, 1f, 0.5f);
        }

        _detail.Visible = _selected != null;
        if (_selected == null) return;

        int max = Crafting.MaxCraftable(_selected, _inventory.All, _inventory.All);
        _quantity = Mathf.Clamp(_quantity, 1, Mathf.Max(1, max));

        _recipeName.Text = _selected.DisplayName;
        _outputIcon.Texture = _selected.Output?.Item?.Icon;
        _outputLabel.Text = $"x{_selected.Output.Count * _quantity}";
        _quantityLabel.Text = _quantity.ToString();

        ClearChildren(_ingredientRows);
        foreach (Ingredient ingredient in _selected.Ingredients)
        {
            int have = _inventory.All.Sum(inv => inv.CountWhere(ingredient.Matches));
            var row = _ingredientRowScene.Instantiate<IngredientRow>();
            _ingredientRows.AddChild(row);
            row.Setup(ingredient, have, ingredient.Count * _quantity);
        }

        _minusButton.Disabled = _quantity <= 1;
        _plusButton.Disabled = _quantity >= max;
        _maxButton.Disabled = _quantity >= max;
        _craftButton.Disabled = max < 1;
    }

    private void OnCraftPressed()
    {
        if (_selected == null) return;
        if (Crafting.Craft(_selected, _quantity, _inventory.All, _inventory.All))
            Crafted?.Invoke();
        Refresh();
    }

    private static void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            parent.RemoveChild(child);
            child.QueueFree();
        }
    }
}