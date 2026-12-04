using System;
using System.Collections.Generic;
using System.Linq;

public static class Crafting
{
    // `sources` are where ingredients are taken from (later: nearby chests too).
    // `destinations` are where the result goes, in priority order.
    public static int MaxCraftable(
        Recipe recipe,
        IReadOnlyList<Inventory> sources,
        IReadOnlyList<Inventory> destinations)
    {
        if (recipe?.Output?.Item == null || recipe.Output.Count <= 0) return 0;

        int max = int.MaxValue;
        foreach (Ingredient ing in recipe.Ingredients)
        {
            if (ing.Count <= 0) continue;
            int have = sources.Sum(inv => inv.CountWhere(ing.Matches));
            max = Math.Min(max, have / ing.Count);
        }

        int space = destinations.Sum(inv => inv.SpaceFor(recipe.Output.Item));
        return Math.Min(max, space / recipe.Output.Count);
    }

    public static bool Craft(
        Recipe recipe,
        int quantity,
        IReadOnlyList<Inventory> sources,
        IReadOnlyList<Inventory> destinations)
    {
        if (quantity <= 0 || quantity > MaxCraftable(recipe, sources, destinations))
            return false;

        foreach (Ingredient ing in recipe.Ingredients)
        {
            int remaining = ing.Count * quantity;
            foreach (Inventory inv in sources)
                remaining -= inv.RemoveWhere(ing.Matches, remaining);
        }

        ItemStack output = new ItemStack(recipe.Output.Item, recipe.Output.Count * quantity);
        foreach (Inventory inv in destinations)
        {
            if (output == null) break;
            output = inv.Add(output);
        }
        return true;
    }
}