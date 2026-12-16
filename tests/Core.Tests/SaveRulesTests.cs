using Core.Save;
using Xunit;

public class SaveRulesTests
{
    [Fact]
    public void HeldItemGoesIntoAFreeBackpackSlot()
    {
        var data = new SaveData { Backpack = { new StackData("a", 1), null }, Hotbar = { null } };

        SaveRules.StowHeld(data, new StackData("b", 1), maxStack: 1);

        Assert.Equal(new StackData("b", 1), data.Backpack[1]);
        Assert.Null(data.Hotbar[0]);
        Assert.Empty(data.LooseItems);
    }

    [Fact]
    public void HeldItemTopsUpStacksThenUsesEmptySlots()
    {
        var data = new SaveData { Backpack = { null, new StackData("a", 8) }, Hotbar = { null } };

        SaveRules.StowHeld(data, new StackData("a", 5), maxStack: 10);

        Assert.Equal(new StackData("a", 10), data.Backpack[1]);
        Assert.Equal(new StackData("a", 3), data.Backpack[0]);
    }

    [Fact]
    public void HeldItemWithNoRoomIsLeftAtThePlayersFeet()
    {
        var data = new SaveData
        {
            Player = new PlayerData { X = 3f, Y = 4f },
            Backpack = { new StackData("a", 1) },
            Hotbar = { new StackData("a", 1) },
        };

        SaveRules.StowHeld(data, new StackData("b", 1), maxStack: 1);

        Assert.Equal(new LooseItemData("b", 1, 3f, 4f), Assert.Single(data.LooseItems));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void OnlyADeadPlayerIsSentToTheStart(int health, bool atStart)
    {
        var data = new SaveData { Player = new PlayerData { Health = health } };

        SaveRules.RespawnIfDead(data);

        Assert.Equal(atStart, data.Player.AtStart);
    }
}
