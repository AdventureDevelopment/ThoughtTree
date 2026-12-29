using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureMessage(ItemCount Captured, TitleText Inbox) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("captured");
}
