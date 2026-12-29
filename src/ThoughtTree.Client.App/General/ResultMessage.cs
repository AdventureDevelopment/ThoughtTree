namespace ThoughtTree.Client.App.General;

public abstract record ResultMessage : ScreenMessage
{
    private protected ResultMessage()
    {
    }

    public abstract IReadOnlyList<MessageValue> Values { get; }
}
