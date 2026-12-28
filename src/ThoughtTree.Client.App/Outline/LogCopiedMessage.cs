using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

public sealed record LogCopiedMessage : ScreenMessage
{
    public override MessageName Name => MessageName.Of("log-copied");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
