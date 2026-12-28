namespace ThoughtTree.Client.App.Export;

public sealed record ReadableFile
{
    internal ReadableFile(ReadableFileName name, ReadOnlyMemory<byte> content)
    {
        this.Name = name;
        this.Content = content;
    }

    public ReadableFileName Name { get; }

    public ReadOnlyMemory<byte> Content { get; }

    public override string ToString() => $"File of {this.Content.Length} bytes";
}
