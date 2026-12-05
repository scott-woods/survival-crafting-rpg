using System;

public static class UIEvents
{
    public static event Action<Inventory> ContainerRequested;
    public static event Action<Conversation, Action> ConversationRequested;

    public static void RequestOpenContainer(Inventory inventory) =>
        ContainerRequested?.Invoke(inventory);
    
    public static void RequestConversation(Conversation conversation, Action onFinished = null) =>
        ConversationRequested?.Invoke(conversation, onFinished);
}