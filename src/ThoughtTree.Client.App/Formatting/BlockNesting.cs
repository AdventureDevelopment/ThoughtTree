namespace ThoughtTree.Client.App.Formatting;

internal sealed class BlockNesting : IBlockVisitor<int>
{
    private static readonly BlockNesting Instance = new();

    public static int Of(IReadOnlyList<NoteBlock> blocks) => blocks.Select(block => block.Accept(Instance)).DefaultIfEmpty(0).Max();

    public int Visit(NoteBlock.Paragraph paragraph) => 0;

    public int Visit(NoteBlock.Heading heading) => 0;

    public int Visit(NoteBlock.BulletList list) => 1 + Deepest(list.Items);

    public int Visit(NoteBlock.NumberedList list) => 1 + Deepest(list.Items);

    public int Visit(NoteBlock.Quote quote) => 1 + Of(quote.Blocks);

    public int Visit(NoteBlock.Table table) => 0;

    public int Visit(NoteBlock.Divider divider) => 0;

    private static int Deepest(IReadOnlyList<ListItem> items) => items.Max(item => Of(item.Blocks));
}
