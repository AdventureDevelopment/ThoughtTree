using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

public sealed record MoveMessage(TitleText Target) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("moved");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
