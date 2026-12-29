using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record ExportMessage(ItemCount Exported, ReadableFileName File) : ResultMessage
{
    public static MessageName Id { get; } = MessageName.Of("exported");

    public override MessageName Name => Id;

    public override IReadOnlyList<MessageValue> Values => [MessageValue.Of(this.Exported), MessageValue.Of(new MessageWords(this.File.Text))];
}
