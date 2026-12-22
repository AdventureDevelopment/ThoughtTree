namespace ThoughtTree.Contracts.Export;

public abstract record ReadDocument
{
    private protected ReadDocument()
    {
    }

    public sealed record Own(IReadOnlyList<ReadableItem> Items) : ReadDocument
    {
        public override string ToString() => $"{nameof(Own)} with {this.Items.Count} items";
    }

    public sealed record NewerVersion : ReadDocument;

    public sealed record Damaged(int Line) : ReadDocument;

    public sealed record NotOwn : ReadDocument;
}
