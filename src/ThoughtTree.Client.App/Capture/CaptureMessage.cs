using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureMessage(ItemCount Captured, TitleText Inbox) : ScreenMessage
{
    public override TShown TextOf<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved, Func<ExportMessage, TShown> exported, Func<TShown> notSaved, Func<ImportMessage, TShown> imported) => captured(this);
}
