using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Export.Formats;

internal abstract record ReadDocument
{
    private protected ReadDocument()
    {
    }

    public virtual string? NamedEncoding => null;

    public virtual bool NeedsDecoding() => false;

    public abstract TResult Accept<TResult>(IDocumentVisitor<TResult> visitor);

    public sealed record Outline(IReadOnlyList<ReadableItem> Items, string Lead, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);

        public override string ToString() => $"{nameof(Outline)} with {this.Items.Count} items and {this.LeftOut.Count} kinds of details left out";
    }

    public sealed record Text(string Content, HeadingSections Headings, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);

        public override string ToString() => $"{nameof(Text)} with {this.Headings.Sections.Count} headings and {this.LeftOut.Count} kinds of details left out";
    }

    public sealed record Damaged(IReadOnlyList<ReadableItem> Items, IReadOnlyList<LeftOutDetail> LeftOut) : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);

        public override string ToString() => $"{nameof(Damaged)} after {this.Items.Count} items";
    }

    public sealed record OtherEncoding(string? Name) : ReadDocument
    {
        public override string? NamedEncoding => this.Name;

        public override bool NeedsDecoding() => true;

        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);

        public override string ToString() => $"{nameof(OtherEncoding)}, {(this.Name is null ? "not named" : "named")}";
    }

    public sealed record BeyondDevice(DocumentBound Bound) : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record NewerVersion : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Empty : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record NeitherFormat : ReadDocument
    {
        public override TResult Accept<TResult>(IDocumentVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
