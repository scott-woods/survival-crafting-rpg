using System.Collections.Generic;
using Godot;

/// <summary>Spawns item pickups that pop out of a destroyed thing (crate, enemy, ...).</summary>
public static class Loot
{
    public static void Drop(PackedScene pickupScene, IEnumerable<ItemEntry> drops, Node2D parent, Vector2 localOrigin)
    {
        if (pickupScene == null || drops == null) return;

        foreach (ItemEntry entry in drops)
        {
            if (entry?.Item == null) continue;
            for (int i = 0; i < entry.Count; i++)
            {
                var pickup = pickupScene.Instantiate<ItemPickup>();
                pickup.Stack = new ItemStack(entry.Item, 1);
                pickup.Position = localOrigin;
                parent.AddChild(pickup);

                float angle = GD.Randf() * Mathf.Tau;
                float speed = 25f + GD.Randf() * 30f;
                float lift = 110f + GD.Randf() * 40f;
                pickup.Launch(Vector2.FromAngle(angle) * speed, lift);
            }
        }
    }
}
