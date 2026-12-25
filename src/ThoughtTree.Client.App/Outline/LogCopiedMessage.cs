namespace ThoughtTree.Client.App.Outline;

public sealed record LogCopiedMessage : ScreenMessage
{
    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
