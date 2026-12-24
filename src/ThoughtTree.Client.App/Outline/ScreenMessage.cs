namespace ThoughtTree.Client.App.Outline;

public abstract record ScreenMessage
{
    private protected ScreenMessage()
    {
    }

    public abstract TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor);
}
