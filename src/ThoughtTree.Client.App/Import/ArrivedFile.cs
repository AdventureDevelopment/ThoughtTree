using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed record ArrivedFile(ItemId Target, ImportSheet Sheet, ReadOnlyMemory<byte> Content)
{
    public override string ToString() => $"File of {this.Content.Length} bytes, {this.Sheet}";
}
