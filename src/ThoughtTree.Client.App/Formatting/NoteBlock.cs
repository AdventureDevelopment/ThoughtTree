namespace ThoughtTree.Client.App.Formatting;

public abstract record NoteBlock
{
    private protected NoteBlock()
    {
    }

    public abstract TResult Accept<TResult>(IBlockVisitor<TResult> visitor);

    public sealed record Paragraph(IReadOnlyList<InlineText> Line) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Heading(HeadingLevel Level, IReadOnlyList<InlineText> Line) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record BulletList(IReadOnlyList<ListItem> Items) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record NumberedList(IReadOnlyList<ListItem> Items) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Quote(IReadOnlyList<NoteBlock> Blocks) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Table(IReadOnlyList<TableRow> Rows) : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }

    public sealed record Divider : NoteBlock
    {
        public override TResult Accept<TResult>(IBlockVisitor<TResult> visitor) => visitor.Visit(this);
    }
}
