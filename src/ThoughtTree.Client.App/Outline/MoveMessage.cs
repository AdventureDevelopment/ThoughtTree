using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client.App.Outline;

public sealed record MoveMessage(TitleText Target) : ScreenMessage
{
    public override TShown Show<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved) => moved(this);
}
