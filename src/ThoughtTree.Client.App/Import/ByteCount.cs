namespace ThoughtTree.Client.App.Import;

public readonly record struct ByteCount(long Value)
{
    private const long BytesPerMegabyte = 1024 * 1024;

    public static ByteCount None { get; } = new(0);

    public ByteCount InMegabytes() => new((this.Value + BytesPerMegabyte - 1) / BytesPerMegabyte);
}
