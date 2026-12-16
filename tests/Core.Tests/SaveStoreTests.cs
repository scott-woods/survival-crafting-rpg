using System;
using System.IO;
using Core.Save;
using Xunit;

public sealed class SaveStoreTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("save-tests").FullName;
    private string SavePath => Path.Combine(_folder, "save.json");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void MissingFileIsANewGameWithoutAnError()
    {
        LoadResult result = new SaveStore(SavePath).Load();

        Assert.Null(result.Data);
        Assert.Null(result.Error);
    }

    [Fact]
    public void WhatIsWrittenLoadsBackSlotForSlot()
    {
        var data = new SaveData
        {
            Player = new PlayerData { X = 12.5f, Y = -3f, FacingX = -1f, FacingY = 0f, Health = 2, SelectedSlot = 4 },
            Hotbar = { null, new StackData("uid://wood", 7) },
            Backpack = { new StackData("uid://goop", 1), null },
            DiscoveredItems = { "uid://wood" },
            KnownRecipes = { "uid://sword" },
            Chests = { ["YSort/Chest"] = new() { null, new StackData("uid://wood", 2) } },
            BrokenObjects = { "YSort/Breakable" },
            LooseItems = { new LooseItemData("uid://wood", 1, 4f, 5f) },
        };
        var store = new SaveStore(SavePath);

        store.Write(data);
        SaveData loaded = store.Load().Data!;

        Assert.Equal(12.5f, loaded.Player.X);
        Assert.Equal(-1f, loaded.Player.FacingX);
        Assert.Equal(2, loaded.Player.Health);
        Assert.Equal(4, loaded.Player.SelectedSlot);
        Assert.Equal(data.Hotbar, loaded.Hotbar);
        Assert.Equal(data.Backpack, loaded.Backpack);
        Assert.Equal(data.DiscoveredItems, loaded.DiscoveredItems);
        Assert.Equal(data.KnownRecipes, loaded.KnownRecipes);
        Assert.Equal(data.Chests["YSort/Chest"], loaded.Chests["YSort/Chest"]);
        Assert.Equal(data.BrokenObjects, loaded.BrokenObjects);
        Assert.Equal(data.LooseItems, loaded.LooseItems);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ \"Version\": 1, \"Play")]
    [InlineData("null")]
    [InlineData("{ \"Version\": 999 }")]
    [InlineData("{ \"Version\": 1, \"Hotbar\": null }")]
    public void UnreadableSaveIsKeptAsABackup(string contents)
    {
        File.WriteAllText(SavePath, contents);

        LoadResult result = new SaveStore(SavePath).Load();

        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.False(File.Exists(SavePath));
        Assert.Equal(contents, File.ReadAllText(result.BackupPath!));
    }

    [Fact]
    public void ASecondBadSaveDoesNotReplaceTheFirstBackup()
    {
        var store = new SaveStore(SavePath);
        File.WriteAllText(SavePath, "first");
        string first = store.Load().BackupPath!;
        File.WriteAllText(SavePath, "second");
        string second = store.Load().BackupPath!;

        Assert.NotEqual(first, second);
        Assert.Equal("first", File.ReadAllText(first));
    }

    [Fact]
    public void AHalfWrittenTempFileDoesNotAffectTheSave()
    {
        var store = new SaveStore(SavePath);
        store.Write(new SaveData { Player = new PlayerData { Health = 3 } });
        File.WriteAllText(SavePath + ".tmp", "{ \"Vers");

        Assert.Equal(3, store.Load().Data!.Player.Health);

        store.Write(new SaveData { Player = new PlayerData { Health = 1 } });
        Assert.Equal(1, store.Load().Data!.Player.Health);
    }
}
