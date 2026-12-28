namespace ThoughtTree.Client.App.General;

public abstract record ScreenMessage
{
    private protected ScreenMessage()
    {
    }

    public abstract MessageName Name { get; }
}
