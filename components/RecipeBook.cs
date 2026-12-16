using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class RecipeBook : Node
{
    [Export] private PlayerInventory _inventory;
    [Export] private Godot.Collections.Array<Recipe> _allRecipes = new();

    private readonly HashSet<Recipe> _known = new();

    public IReadOnlyCollection<Recipe> Known => _known;
    public event Action<Recipe> Unlocked;

    public override void _Ready()
    {
        foreach (Recipe r in _allRecipes)
            if (r.KnownFromStart) _known.Add(r);

        _inventory.ItemDiscovered += OnItemDiscovered;
    }

    public bool Knows(Recipe recipe) => _known.Contains(recipe);

    /// <summary>
    /// Loading a save: learns the saved recipes, plus any unlocked by an item already discovered
    /// (so recipes added after the save was made are learned too). Announces nothing.
    /// </summary>
    public void Restore(Predicate<Recipe> wasKnown, IReadOnlyCollection<ItemDef> discovered)
    {
        foreach (Recipe r in _allRecipes)
            if (wasKnown(r) || discovered.Contains(r.UnlockedByItem)) _known.Add(r);
    }

    public bool Unlock(Recipe recipe)
    {
        GD.Print($"Unlocked {recipe.DisplayName}");
        if (recipe == null || !_known.Add(recipe)) return false;
        Unlocked?.Invoke(recipe);
        return true;
    }

    private void OnItemDiscovered(ItemDef item)
    {
        foreach (Recipe r in _allRecipes)
            if (r.UnlockedByItem == item) Unlock(r);
    }
}