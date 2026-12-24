using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record NotSavedMessage : ScreenMessage
{
    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
