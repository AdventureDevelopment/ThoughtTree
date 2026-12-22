namespace ThoughtTree.Client.App.Export;

public sealed record ReadableFile(ReadableFileName Name, ReadOnlyMemory<byte> Content)
{
    public override string ToString() => $"File of {this.Content.Length} bytes";
}
