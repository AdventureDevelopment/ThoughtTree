using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.General;

public abstract record ScreenMessage
{
    private protected ScreenMessage()
    {
    }

    public abstract MessageName Name { get; }

    public abstract TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor);
}
