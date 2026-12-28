using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureMessage(ItemCount Captured, TitleText Inbox) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("captured");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
