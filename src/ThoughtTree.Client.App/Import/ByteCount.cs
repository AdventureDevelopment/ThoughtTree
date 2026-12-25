using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Import;

public readonly record struct ByteCount(long Value)
{
    private const long BytesPerMegabyte = 1024 * 1024;

    public ByteCount InMegabytes() => new((this.Value + BytesPerMegabyte - 1) / BytesPerMegabyte);

    internal LogSize ForTheLog() => new(this.Value);
}
