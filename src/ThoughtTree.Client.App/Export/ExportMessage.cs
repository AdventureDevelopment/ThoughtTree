using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportMessage(ItemCount Exported, ReadableFileName File) : ScreenMessage
{
    public override MessageName Name => MessageName.Of("exported");
}
