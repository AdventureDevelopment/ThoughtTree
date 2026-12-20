namespace ThoughtTree.Client.App.Formatting;

internal sealed class FirstLinkFinder : IBlockVisitor<LinkTarget?>, IInlineVisitor<LinkTarget?>
{
    private static readonly FirstLinkFinder Instance = new();

    public static LinkTarget? In(IReadOnlyList<NoteBlock> blocks) => blocks.Select(block => block.Accept(Instance)).FirstOrDefault(link => link is not null);

    public LinkTarget? Visit(NoteBlock.Paragraph paragraph) => InLine(paragraph.Line);

    public LinkTarget? Visit(NoteBlock.Heading heading) => InLine(heading.Line);

    public LinkTarget? Visit(NoteBlock.BulletList list) => InItems(list.Items);

    public LinkTarget? Visit(NoteBlock.NumberedList list) => InItems(list.Items);

    public LinkTarget? Visit(NoteBlock.Quote quote) => In(quote.Blocks);

    public LinkTarget? Visit(NoteBlock.Table table) => table.Rows.SelectMany(row => row.Cells).Select(InLine).FirstOrDefault(link => link is not null);

    public LinkTarget? Visit(NoteBlock.Divider divider) => null;

    public LinkTarget? Visit(InlineText.Plain plain) => null;

    public LinkTarget? Visit(InlineText.Code code) => null;

    public LinkTarget? Visit(InlineText.Strong strong) => InLine(strong.Parts);

    public LinkTarget? Visit(InlineText.Emphasis emphasis) => InLine(emphasis.Parts);

    public LinkTarget? Visit(InlineText.Strikethrough strikethrough) => InLine(strikethrough.Parts);

    public LinkTarget? Visit(InlineText.Link link) => link.Target;

    public LinkTarget? Visit(InlineText.Picture picture) => null;

    public LinkTarget? Visit(InlineText.LineBreak lineBreak) => null;

    private static LinkTarget? InLine(IReadOnlyList<InlineText> parts) => parts.Select(part => part.Accept(Instance)).FirstOrDefault(link => link is not null);

    private static LinkTarget? InItems(IReadOnlyList<ListItem> items) => items.Select(item => In(item.Blocks)).FirstOrDefault(link => link is not null);
}
