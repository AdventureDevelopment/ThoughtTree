using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportMessage(ItemCount Exported, ReadableFileName File) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("exported");

    public override TResult Accept<TResult>(IScreenMessageVisitor<TResult> visitor) => visitor.Visit(this);
}
