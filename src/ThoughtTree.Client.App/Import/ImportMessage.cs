using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportMessage(ItemCount Imported, TitleText Into, ReportKept Report) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("imported");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);

    public override string ToString() => $"{this.Imported.Value} items imported, {this.Report}";
}
