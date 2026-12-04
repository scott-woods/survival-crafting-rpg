/// <summary>
/// Representation of items in an inventory
/// </summary>
public class ItemStack
{
    public ItemDef Def { get; }
    public int Count { get; set; }
    public int SpaceLeft => Def.MaxStack - Count;

    public ItemStack(ItemDef def, int count = 1)
    {
        Def = def;
        Count = count;
    }
}