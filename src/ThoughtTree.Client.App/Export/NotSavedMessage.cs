using ThoughtTree.Client.App.General;

using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record NotSavedMessage : ScreenMessage
{
    public override MessageName Name => MessageName.Of("not-saved");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
