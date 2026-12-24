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

    public abstract TResult Accept<TResult>(IChosenFileVisitor<TResult> visitor);

    private sealed record Handed(ChosenFileName Name, ReadOnlyMemory<byte> Content) : ChosenFile
    {
        public override TResult Accept<TResult>(IChosenFileVisitor<TResult> visitor) => visitor.VisitHanded(this.Name, this.Content);

        public override string ToString() => $"File of {this.Content.Length} bytes";
    }

    private sealed record NothingChosen : ChosenFile
    {
        public override TResult Accept<TResult>(IChosenFileVisitor<TResult> visitor) => visitor.VisitClosed();
    }

    private sealed record Oversized(ChosenFileName Name, ByteCount Size) : ChosenFile
    {
        public override TResult Accept<TResult>(IChosenFileVisitor<TResult> visitor) => visitor.VisitTooLarge(this.Name, this.Size);

        public override string ToString() => $"File too large, {this.Size.Value} bytes";
    }

    private sealed record Withheld(ChosenFileName Name) : ChosenFile
    {
        public override TResult Accept<TResult>(IChosenFileVisitor<TResult> visitor) => visitor.VisitNotHandedOver(this.Name);

        public override string ToString() => "File not handed over";
    }
}
