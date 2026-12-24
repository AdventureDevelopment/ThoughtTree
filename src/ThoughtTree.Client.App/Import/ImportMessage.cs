using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportMessage(ItemCount Imported, TitleText Into, ReportKept Report) : ScreenMessage
{
    public override TShown TextOf<TShown>(Func<CaptureMessage, TShown> captured, Func<MoveMessage, TShown> moved, Func<ExportMessage, TShown> exported, Func<TShown> notSaved, Func<ImportMessage, TShown> imported) => imported(this);

    public override string ToString() => $"{this.Imported.Value} items imported, {this.Report}";
}
