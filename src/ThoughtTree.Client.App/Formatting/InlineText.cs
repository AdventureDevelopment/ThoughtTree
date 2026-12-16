namespace ThoughtTree.Client.App.Formatting;

public abstract record InlineText
{
    private protected InlineText()
    {
    }

    internal virtual string? PlainWords => null;

    public abstract TResult Accept<TResult>(IInlineVisitor<TResult> visitor);

    public sealed record Plain : InlineText
    {
        internal Plain(string text)
        {
            this.Text = text;
        }

        public string Text { get; }

        internal override string? PlainWords => this.Text;

        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Code : InlineText
    {
        internal Code(string text)
        {
            this.Text = text;
        }

        public string Text { get; }

        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Strong(IReadOnlyList<InlineText> Parts) : InlineText
    {
        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Emphasis(IReadOnlyList<InlineText> Parts) : InlineText
    {
        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Strikethrough(IReadOnlyList<InlineText> Parts) : InlineText
    {
        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Link(IReadOnlyList<InlineText> Parts, LinkTarget Target) : InlineText
    {
        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Picture : InlineText
    {
        internal Picture(IReadOnlyList<InlineText> description, string address)
        {
            this.Description = description;
            this.Address = address;
        }

        public IReadOnlyList<InlineText> Description { get; }

        public string Address { get; }

        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record LineBreak : InlineText
    {
        public override TResult Accept<TResult>(IInlineVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
