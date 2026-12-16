namespace ThoughtTree.Client.App.Formatting;

public sealed record NoteBlock
{
    private NoteBlock(BlockElement element)
    {
        this.Element = element;
    }

    public BlockElement Element { get; }

    public HeadingLevel Level { get; private init; } = HeadingLevel.None;

    public IReadOnlyList<InlineText> Line { get; private init; } = [];

    public IReadOnlyList<NoteBlock> Blocks { get; private init; } = [];

    public IReadOnlyList<TableRow> Rows { get; private init; } = [];

    internal static NoteBlock Divider { get; } = new(BlockElement.Divider);

    internal static NoteBlock Paragraph(IReadOnlyList<InlineText> line) => new(BlockElement.Paragraph) { Line = line };

    internal static NoteBlock Heading(HeadingLevel level, IReadOnlyList<InlineText> line) => new(BlockElement.Heading) { Level = level, Line = line };

    internal static NoteBlock BulletList(IReadOnlyList<IReadOnlyList<NoteBlock>> items) => new(BlockElement.BulletList) { Blocks = Items(items) };

    internal static NoteBlock NumberedList(IReadOnlyList<IReadOnlyList<NoteBlock>> items) => new(BlockElement.NumberedList) { Blocks = Items(items) };

    internal static NoteBlock Quote(IReadOnlyList<NoteBlock> blocks) => new(BlockElement.Quote) { Blocks = blocks };

    internal static NoteBlock Table(IReadOnlyList<TableRow> rows) => new(BlockElement.Table) { Rows = rows };

    private static List<NoteBlock> Items(IReadOnlyList<IReadOnlyList<NoteBlock>> items) =>
        items.Select(item => new NoteBlock(BlockElement.ListItem) { Blocks = item }).ToList();
}
