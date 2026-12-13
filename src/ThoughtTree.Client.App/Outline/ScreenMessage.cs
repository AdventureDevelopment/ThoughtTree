using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client.App.Outline;

public abstract record ScreenMessage
{
    private protected ScreenMessage()
    {
    }

    public abstract TShown Show<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved);
}
