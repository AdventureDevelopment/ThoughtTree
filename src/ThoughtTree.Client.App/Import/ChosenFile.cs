namespace ThoughtTree.Client.App.Import;

public abstract record ChosenFile
{
    private protected ChosenFile()
    {
    }

    public static ChosenFile Closed { get; } = new NothingChosen();

    public static ChosenFile Of(ChosenFileName name, ReadOnlyMemory<byte> content) => new Handed(name, content);

    public static ChosenFile TooLarge(ChosenFileName name, ByteCount size) => new Oversized(name, size);

    public static ChosenFile NotHandedOver(ChosenFileName name) => new Withheld(name);

    public abstract TResult Match<TResult>(Func<ChosenFileName, ReadOnlyMemory<byte>, TResult> handed, Func<TResult> closed, Func<ChosenFileName, ByteCount, TResult> tooLarge, Func<ChosenFileName, TResult> notHandedOver);

    private sealed record Handed(ChosenFileName Name, ReadOnlyMemory<byte> Content) : ChosenFile
    {
        public override TResult Match<TResult>(Func<ChosenFileName, ReadOnlyMemory<byte>, TResult> handed, Func<TResult> closed, Func<ChosenFileName, ByteCount, TResult> tooLarge, Func<ChosenFileName, TResult> notHandedOver) => handed(this.Name, this.Content);

        public override string ToString() => $"File of {this.Content.Length} bytes";
    }

    private sealed record NothingChosen : ChosenFile
    {
        public override TResult Match<TResult>(Func<ChosenFileName, ReadOnlyMemory<byte>, TResult> handed, Func<TResult> closed, Func<ChosenFileName, ByteCount, TResult> tooLarge, Func<ChosenFileName, TResult> notHandedOver) => closed();
    }

    private sealed record Oversized(ChosenFileName Name, ByteCount Size) : ChosenFile
    {
        public override TResult Match<TResult>(Func<ChosenFileName, ReadOnlyMemory<byte>, TResult> handed, Func<TResult> closed, Func<ChosenFileName, ByteCount, TResult> tooLarge, Func<ChosenFileName, TResult> notHandedOver) => tooLarge(this.Name, this.Size);

        public override string ToString() => $"File too large, {this.Size.Value} bytes";
    }

    private sealed record Withheld(ChosenFileName Name) : ChosenFile
    {
        public override TResult Match<TResult>(Func<ChosenFileName, ReadOnlyMemory<byte>, TResult> handed, Func<TResult> closed, Func<ChosenFileName, ByteCount, TResult> tooLarge, Func<ChosenFileName, TResult> notHandedOver) => notHandedOver(this.Name);

        public override string ToString() => "File not handed over";
    }
}
