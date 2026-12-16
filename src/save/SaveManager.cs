using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Core.Save;
using Godot;

/// <summary>
/// Loads the save into the world when the scene starts and writes it back out. The file format
/// and its rules are in core/; this only moves state between nodes and <see cref="SaveData"/>.
///
/// Must sit after everything it restores and before the HUD in the scene tree, so that it runs
/// once those nodes are ready and the HUD starts out showing the loaded state.
///
/// Items and recipes are saved by resource UID. Placed objects are saved by their path from
/// this node's parent, so renaming or moving one in the editor makes it a new object.
/// </summary>
public partial class SaveManager : Node
{
    private const string FilePath = "user://save.json";

    [Export] private Player _player;
    [Export] private PlayerInventory _inventory;
    [Export] private RecipeBook _recipeBook;
    [Export] private Health _health;
    [Export] private Hud _hud;
    /// <summary>Where loose items are put back; the same y-sorted node the world objects are in.</summary>
    [Export] private Node2D _pickupParent;
    [Export] private PackedScene _pickupScene;
    [Export] private float _autosaveSeconds = 60f;

    private readonly HashSet<string> _broken = new();
    private SaveStore _store;
    private bool _enabled = true;
    private bool _savePending;

    private Node World => GetParent();

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;   // keep saving while dialogue pauses the tree

        _store = new SaveStore(ProjectSettings.GlobalizePath(FilePath));
        SaveData data = Load();
        if (data != null) Apply(data);

        foreach (Breakable breakable in InWorld<Breakable>(Breakable.Group))
        {
            string id = IdOf(breakable);
            breakable.Broke += () =>
            {
                _broken.Add(id);
                RequestSave();
            };
        }
        _recipeBook.Unlocked += _ => RequestSave();
        _hud.ContainerClosed += RequestSave;
        _player.Respawning += Save;

        var timer = new Timer { WaitTime = _autosaveSeconds, IgnoreTimeScale = true, Autostart = true };
        timer.Timeout += Save;
        AddChild(timer);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest) Save();
    }

    /// <summary>
    /// Saves at the end of the frame. Events arrive mid-change: a recipe unlocks while the item
    /// that unlocked it is both in the inventory and still on the ground.
    /// </summary>
    private void RequestSave()
    {
        if (_savePending) return;
        _savePending = true;
        Callable.From(Save).CallDeferred();
    }

    private void Save()
    {
        _savePending = false;
        if (!_enabled || !IsInsideTree()) return;

        try
        {
            _store.Write(Snapshot());
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GD.PushError($"Could not save: {e.Message}");
        }
    }

    private SaveData Load()
    {
        try
        {
            LoadResult result = _store.Load();
            if (result.Error != null)
                GD.PushError($"Unreadable save, kept as {result.BackupPath}. Starting a new game. {result.Error}");
            return result.Data;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _enabled = false;   // the old save couldn't be moved aside, so don't write over it
            GD.PushError($"Could not read or back up the save; saving is off for this run. {e.Message}");
            return null;
        }
    }

    private SaveData Snapshot()
    {
        var data = new SaveData
        {
            Player = new PlayerData
            {
                X = _player.GlobalPosition.X,
                Y = _player.GlobalPosition.Y,
                FacingX = _player.Facing.X,
                FacingY = _player.Facing.Y,
                Health = _health.Current,
                SelectedSlot = _inventory.SelectedSlot,
            },
            Hotbar = Slots(_inventory.Hotbar),
            Backpack = Slots(_inventory.Backpack),
            DiscoveredItems = _inventory.Discovered.Select(IdOf).ToList(),
            KnownRecipes = _recipeBook.Known.Select(IdOf).ToList(),
            BrokenObjects = _broken.ToList(),
        };

        foreach (Chest chest in InWorld<Chest>(Chest.Group))
            data.Chests[IdOf(chest)] = Slots(chest.Inventory);

        foreach (ItemPickup pickup in InWorld<ItemPickup>(ItemPickup.Group))
            data.LooseItems.Add(new LooseItemData(IdOf(pickup.Stack.Def), pickup.Stack.Count,
                pickup.GlobalPosition.X, pickup.GlobalPosition.Y));

        ItemStack held = _hud.HeldStack;
        if (held != null) SaveRules.StowHeld(data, ToData(held), held.Def.MaxStack);
        SaveRules.RespawnIfDead(data);

        return data;
    }

    // Anything saved that no longer exists is skipped.
    private void Apply(SaveData data)
    {
        // Discovery and recipes go first, so filling the slots doesn't announce anything.
        _inventory.RestoreDiscovered(data.DiscoveredItems.Select(LoadItem).Where(item => item != null));
        var known = data.KnownRecipes.ToHashSet();
        _recipeBook.Restore(recipe => known.Contains(IdOf(recipe)), _inventory.Discovered);

        Fill(_inventory.Hotbar, data.Hotbar);
        Fill(_inventory.Backpack, data.Backpack);
        _inventory.Select(Mathf.Clamp(data.Player.SelectedSlot, 0, PlayerInventory.HotbarSize - 1));

        PlayerData player = data.Player;
        if (!player.AtStart)
            _player.Restore(new Vector2(player.X, player.Y),
                new Vector2(player.FacingX, player.FacingY), player.Health);

        foreach (Chest chest in InWorld<Chest>(Chest.Group))
            if (data.Chests.TryGetValue(IdOf(chest), out List<StackData> slots))
                Fill(chest.Inventory, slots);

        foreach (Breakable breakable in InWorld<Breakable>(Breakable.Group))
        {
            string id = IdOf(breakable);
            if (!data.BrokenObjects.Contains(id)) continue;
            _broken.Add(id);
            breakable.QueueFree();
        }

        foreach (LooseItemData loose in data.LooseItems)
        {
            ItemDef item = LoadItem(loose.Item);
            if (item == null) continue;

            var pickup = _pickupScene.Instantiate<ItemPickup>();
            pickup.Stack = new ItemStack(item, loose.Count);
            pickup.Position = _pickupParent.ToLocal(new Vector2(loose.X, loose.Y));
            _pickupParent.AddChild(pickup);
        }
    }

    /// <summary>This scene's nodes in a group, leaving out any on their way to being freed.</summary>
    private IEnumerable<T> InWorld<T>(string group) where T : Node =>
        GetTree().GetNodesInGroup(group).OfType<T>()
            .Where(node => !node.IsQueuedForDeletion() && World.IsAncestorOf(node));

    private string IdOf(Node node) => World.GetPathTo(node).ToString();

    private static string IdOf(Resource resource) => ResourceUid.PathToUid(resource.ResourcePath);

    private static ItemDef LoadItem(string id)
    {
        // Asking the loader about a deleted UID logs an engine error, so check that first.
        if (id.StartsWith("uid://") && !ResourceUid.HasId(ResourceUid.TextToId(id))) return null;
        return ResourceLoader.Exists(id) ? GD.Load<Resource>(id) as ItemDef : null;
    }

    private static StackData ToData(ItemStack stack) => new(IdOf(stack.Def), stack.Count);

    private static List<StackData> Slots(Inventory inventory) =>
        Enumerable.Range(0, inventory.Size)
            .Select(i => inventory[i] == null ? null : ToData(inventory[i]))
            .ToList();

    private static void Fill(Inventory inventory, List<StackData> slots)
    {
        for (int i = 0; i < inventory.Size; i++)
        {
            StackData saved = i < slots.Count ? slots[i] : null;
            ItemDef item = saved == null ? null : LoadItem(saved.Item);
            inventory.Set(i, item == null ? null : new ItemStack(item, saved.Count));
        }
    }
}
