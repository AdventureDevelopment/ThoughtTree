using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client.App.Outline;

public abstract record ScreenMessage
{
    private protected ScreenMessage()
    {
    }

    public abstract TShown TextOf<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved);
}
