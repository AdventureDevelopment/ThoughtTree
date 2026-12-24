using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportMessage(ItemCount Exported, ReadableFileName File) : ScreenMessage
{
    public override TShown TextOf<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved, Func<ExportMessage, TShown> exported, Func<TShown> notSaved, Func<ImportMessage, TShown> imported) => exported(this);
}
