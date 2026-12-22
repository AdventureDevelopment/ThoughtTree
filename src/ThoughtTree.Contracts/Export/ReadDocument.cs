using ThoughtTree.Contracts.Formatting;

namespace ThoughtTree.Contracts.Export;

public abstract record ReadDocument
{
    private protected ReadDocument()
    {
    }

    public sealed record Outline(IReadOnlyList<ReadableItem> Items, string Lead, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override string ToString() => $"{nameof(Outline)} with {this.Items.Count} items and {this.LeftOut.Count} kinds of details left out";
    }

    public sealed record Text(string Content, HeadingSections Headings, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override string ToString() => $"{nameof(Text)} with {this.Headings.Sections.Count} headings and {this.LeftOut.Count} kinds of details left out";
    }

    public sealed record Damaged(IReadOnlyList<ReadableItem> Items, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override string ToString() => $"{nameof(Damaged)} after {this.Items.Count} items";
    }

    public sealed record OtherEncoding(string? Name) : ReadDocument
    {
        public override string ToString() => $"{nameof(OtherEncoding)}, {(this.Name is null ? "not named" : "named")}";
    }

    public sealed record BeyondDevice(DocumentBound Bound) : ReadDocument;

    public sealed record NewerVersion : ReadDocument;

    public sealed record Empty : ReadDocument;

    public sealed record NeitherFormat : ReadDocument;
}
