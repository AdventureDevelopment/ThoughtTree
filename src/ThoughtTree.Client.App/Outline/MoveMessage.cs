using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Outline;

public sealed record MoveMessage(TitleText Target) : ScreenMessage
{
    public override TShown TextOf<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved, Func<ExportMessage, TShown> exported, Func<TShown> notSaved, Func<ImportMessage, TShown> imported) => moved(this);
}
