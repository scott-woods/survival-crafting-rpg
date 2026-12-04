using System;

public static class UIEvents
{
    public static event Action<Inventory> ContainerRequested;

    public static void RequestOpenContainer(Inventory inventory) =>
        ContainerRequested?.Invoke(inventory);
}