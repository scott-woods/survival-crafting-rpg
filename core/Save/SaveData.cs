namespace Core.Save;

/// <summary>Everything written to the save file. Each feature adds what it saves here.</summary>
public sealed class SaveData
{
    public const int CurrentVersion = 1;

    public int Version { get; set; } = CurrentVersion;
    public PlayerData Player { get; set; } = new();

    /// <summary>Slot for slot; null is an empty slot.</summary>
    public List<StackData?> Hotbar { get; set; } = new();
    public List<StackData?> Backpack { get; set; } = new();

    public List<string> DiscoveredItems { get; set; } = new();
    public List<string> KnownRecipes { get; set; } = new();

    public Dictionary<string, List<StackData?>> Chests { get; set; } = new();
    public List<string> BrokenObjects { get; set; } = new();
    public List<LooseItemData> LooseItems { get; set; } = new();
}

public sealed class PlayerData
{
    /// <summary>True: start fresh at the start point with full health; position is ignored.</summary>
    public bool AtStart { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float FacingX { get; set; }
    public float FacingY { get; set; } = 1f;
    public int Health { get; set; }
    public int SelectedSlot { get; set; }
}

public sealed record StackData(string Item, int Count);

public sealed record LooseItemData(string Item, int Count, float X, float Y);
