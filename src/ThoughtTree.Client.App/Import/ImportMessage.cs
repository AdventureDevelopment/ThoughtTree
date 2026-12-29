using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportMessage(ItemCount Imported, TitleText Into, ReportKept Report) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("imported");

    public override string ToString() => $"{this.Imported.Value} items imported, {this.Report}";
}
